using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api
{
    /// <summary>
    /// Komfort-Upload über <see cref="IBigFileApi"/>: Start, Append in Chunks, Finish.
    /// Bei Fehler oder Abbruch wird der Upload serverseitig abgebrochen (Cancel).
    /// Funktioniert auf allen Plattformen, da nur sequenziell aus einem <see cref="IStreamSource"/> gelesen wird.
    /// </summary>
    public static class BigFileApiExtensions
    {
        public const int DEFAULT_CHUNK_SIZE = 4 * 1024 * 1024;

        public static async Task UploadAsync(this IBigFileApi api, string path, IStreamSource source,
            int chunkSize = DEFAULT_CHUNK_SIZE, IProgress<long>? progress = null,
            CancellationToken ct = default)
        {
            if (api == null) throw new ArgumentNullException(nameof(api));
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (chunkSize <= 0) throw new ArgumentOutOfRangeException(nameof(chunkSize));

            Guid uuid = await api.StartAsync(path, ct).ConfigureAwait(false);

            try
            {
                await using (Stream stream = await source.OpenReadAsync(ct).ConfigureAwait(false))
                {
                    byte[] buffer = new byte[chunkSize];
                    long total = 0;

                    while (true)
                    {
                        int count = await ReadChunkAsync(stream, buffer, ct).ConfigureAwait(false);
                        if (count == 0) break;

                        using (MemoryStream chunk = new MemoryStream(buffer, 0, count, false))
                        {
                            await api.AppendAsync(uuid, chunk, ct).ConfigureAwait(false);
                        }

                        total += count;
                        progress?.Report(total);

                        if (count < chunkSize) break; // Ende erreicht
                    }
                }

                await api.FinishAsync(uuid, ct).ConfigureAwait(false);
            }
            catch
            {
                try
                {
                    await api.CancelAsync(uuid, CancellationToken.None).ConfigureAwait(false);
                }
                catch
                {
                    // Aufräumen ist Best-Effort, die ursprüngliche Exception zählt.
                }

                throw;
            }
        }

        // Füllt den Puffer vollständig, außer das Stream-Ende wird vorher erreicht.
        private static async Task<int> ReadChunkAsync(Stream stream, byte[] buffer, CancellationToken ct)
        {
            int total = 0;

            while (total < buffer.Length)
            {
                int read = await stream.ReadAsync(buffer, total, buffer.Length - total, ct)
                    .ConfigureAwait(false);
                if (read == 0) break;
                total += read;
            }

            return total;
        }
    }
}