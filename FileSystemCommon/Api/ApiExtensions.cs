using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Files.Change;
using FileSystemCommon.Api.Models.FileSystem.Folders.Change;

namespace FileSystemCommon.Api
{
    public static class ApiExtensions
    {
        private const long BIG_FILE_SIZE = 30 * 1024 * 1024; // 30 MB
        private const int BIG_FILE_CHUNK_SIZE = 5 * 1024 * 1024; // 5 MB

        private static readonly SemaphoreSlim ensureSem = new SemaphoreSlim(1, 1);

        extension(IApi api)
        {
            /// <summary>true, wenn der Server erreichbar ist und korrekt auf Ping antwortet.</summary>
            public async Task<bool> TryPingAsync(CancellationToken ct = default)
            {
                try
                {
                    return IsSuccessText(await api.Ping.PingAsync(ct).ConfigureAwait(false));
                }
                catch (Exception e) when (e is not OperationCanceledException)
                {
                    System.Diagnostics.Debug.WriteLine(e);
                    return false;
                }
            }

            /// <summary>
            /// true, wenn der Cookie gültig ist. Eine Fehlerantwort des Servers (z.B. 401) zählt als
            /// "nicht angemeldet", Verbindungsfehler werden weitergereicht.
            /// </summary>
            public async Task<bool> IsAuthorizedAsync(CancellationToken ct = default)
            {
                try
                {
                    return IsSuccessText(await api.Ping.PingAuthAsync(ct).ConfigureAwait(false));
                }
                catch (ApiException)
                {
                    return false;
                }
            }

            /// <summary>Prüft Erreichbarkeit, meldet bei Bedarf an und liefert die Server-Konfiguration.</summary>
            public async Task EnsureAsync(CancellationToken ct = default)
            {
                await ensureSem.WaitAsync(ct).ConfigureAwait(false);

                try
                {
                    if (!await api.TryPingAsync(ct).ConfigureAwait(false))
                    {
                        Console.WriteLine($"Could not reach server: {api.BaseUrl}");
                        throw new Exception("Could not reach server");
                    }

                    ct.ThrowIfCancellationRequested();
                    if (!await api.IsAuthorizedAsync(ct).ConfigureAwait(false))
                    {
                        try
                        {
                            await api.LoginAsync(false, ct).ConfigureAwait(false);
                        }
                        catch (Exception e) when (!(e is OperationCanceledException))
                        {
                            Console.WriteLine($"Could not login at server: {api.BaseUrl}");
                            throw new Exception("Could not login at server", e);
                        }
                    }

                    ct.ThrowIfCancellationRequested();
                    if (!await api.IsAuthorizedAsync(ct).ConfigureAwait(false))
                    {
                        Console.WriteLine($"Could not authenticate at server: {api.BaseUrl}");
                        throw new Exception("Could not authenticate at server");
                    }

                    ct.ThrowIfCancellationRequested();
                }
                finally
                {
                    ensureSem.Release();
                }
            }

            public async Task EnsureLoopAsync(CancellationToken ct = default, int tries = 10,
                int timeout = 1000)
            {
                Exception? lastException = null;

                for (int i = 0; i < tries; i++)
                {
                    try
                    {
                        await api.EnsureAsync(ct).ConfigureAwait(false);
                        return;
                    }
                    catch (Exception e) when (!(e is OperationCanceledException))
                    {
                        lastException = e;
                    }

                    await Task.Delay(timeout, ct).ConfigureAwait(false);
                }

                throw new Exception("Could not ensure server connection", lastException);
            }

            /// <summary>Kleine Dateien in einem Request, große Dateien in Chunks (BigFile).</summary>
            public async Task UploadFileAsync(string serverFilePath, string localFilePath,
                IProgress<long>? progress = null, CancellationToken ct = default)
            {
                FileInfo fileInfo = new FileInfo(localFilePath);
                IStreamSource source = StreamSource.FromFile(localFilePath);

                if (fileInfo.Length <= BIG_FILE_SIZE)
                {
                    await api.Files.WriteAsync(serverFilePath, source, progress, ct).ConfigureAwait(false);
                }
                else
                {
                    await api.BigFile.UploadAsync(serverFilePath, source, BIG_FILE_CHUNK_SIZE, progress, ct)
                        .ConfigureAwait(false);
                }
            }

            /// <summary>
            /// Lädt in eine temporäre .part-Datei und ersetzt erst bei Erfolg die Zieldatei. Ein Abbruch
            /// hinterlässt keine halbe Datei und überschreibt keine vorhandene.
            /// </summary>
            public async Task DownloadFileAsync(string serverFilePath, string localFilePath,
                IProgress<long>? progress = null, CancellationToken ct = default)
            {
                string tempPath = localFilePath + ".part";

                try
                {
                    await api.Files.DownloadAsync(serverFilePath, StreamTarget.FromFile(tempPath), progress, ct)
                        .ConfigureAwait(false);

                    if (File.Exists(localFilePath)) File.Delete(localFilePath);
                    File.Move(tempPath, localFilePath);
                }
                catch
                {
                    try
                    {
                        if (File.Exists(tempPath)) File.Delete(tempPath);
                    }
                    catch
                    {
                        // Aufräumen ist Best-Effort, die ursprüngliche Exception zählt.
                    }

                    throw;
                }
            }

            /// <summary>Alle Datei-Änderungen seit <paramref name="since"/>, Seite für Seite per Callback.</summary>
            public async Task GetAllFileChangesAsync(string serverFolderPath, DateTime since,
                Func<FileChangeInfo, Task> onItemFunc, int pageSize = 1000, CancellationToken ct = default)
            {
                int page = 0;

                while (true)
                {
                    FileChangeResult result = await api.Folders
                        .GetFileChangesAsync(serverFolderPath, since, page, pageSize, ct).ConfigureAwait(false);

                    foreach (FileChangeInfo change in result.Changes)
                    {
                        await onItemFunc(change).ConfigureAwait(false);
                    }

                    if (!result.HasMore) break;
                    page++;
                }
            }

            public async Task<List<FileChangeInfo>> GetAllFileChangesAsync(string serverFolderPath, DateTime since, int pageSize = 1000, CancellationToken ct = default)
            {
                List<FileChangeInfo> changes = new List<FileChangeInfo>();
                await api.GetAllFileChangesAsync(serverFolderPath, since, change =>
                {
                    changes.Add(change);
                    return Task.CompletedTask;
                }, pageSize, ct).ConfigureAwait(false);

                return changes;
            }

            /// <summary>Alle Ordner-Änderungen seit <paramref name="since"/>, Seite für Seite per Callback.</summary>
            public async Task GetAllFolderChangesAsync(string serverFolderPath, DateTime since,
                Func<FolderChangeInfo, Task> onItemFunc, int pageSize = 1000, CancellationToken ct = default)
            {
                int page = 0;

                while (true)
                {
                    FolderChangeResult result = await api.Folders
                        .GetFolderChangesAsync(serverFolderPath, since, page, pageSize, ct).ConfigureAwait(false);

                    foreach (FolderChangeInfo change in result.Changes)
                    {
                        await onItemFunc(change).ConfigureAwait(false);
                    }

                    if (!result.HasMore) break;
                    page++;
                }
            }

            public async Task<List<FolderChangeInfo>> GetAllFolderChangesAsync(string serverFolderPath, DateTime since, int pageSize = 1000, CancellationToken ct = default)
            {
                List<FolderChangeInfo> changes = new List<FolderChangeInfo>();
                await api.GetAllFolderChangesAsync(serverFolderPath, since, change =>
                {
                    changes.Add(change);
                    return Task.CompletedTask;
                }, pageSize, ct).ConfigureAwait(false);

                return changes;
            }
        }

        // Der Server liefert "Success" als Text; alles andere (z.B. eine HTML-Login-Seite) gilt als Fehler.
        private static bool IsSuccessText(string? text)
        {
            return text != null && text.Trim().Trim('"') == "Success";
        }
    }
}
