using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FileSystemCommon;
using FileSystemCommon.Api;
using FileSystemCommon.Models;
using FileSystemCommon.Models.Auth;
using FileSystemCommon.Models.Configuration;
using FileSystemCommon.Models.FileSystem.Content;
using FileSystemCommon.Models.FileSystem.Files;
using FileSystemCommon.Models.FileSystem.Files.Change;
using FileSystemCommon.Models.FileSystem.Files.Many;
using FileSystemCommon.Models.FileSystem.Folders;
using FileSystemCommon.Models.FileSystem.Folders.Change;
using FileSystemCommon.Models.Share;
using FileSystemCommon.Models.Users;

namespace FileSystemCLI.Services
{
    /// <summary>
    /// <see cref="IApi"/> über HttpClient. Der Auth-Cookie liegt im CookieContainer des
    /// HttpClientHandlers und wird von <see cref="LoginAsync"/> gesetzt.
    /// </summary>
    public class Api : IApi
    {
        private readonly ApiHttp http;
        private readonly AuthApi auth;

        public string BaseUrl { get; }
        
        public string Username { get; }

        public string Password { get; }


        public IAuthApi Auth => auth;
        public IBigFileApi BigFile { get; }
        public IConfigApi Config { get; }
        public IFilesApi Files { get; }
        public IFoldersApi Folders { get; }
        public IPingApi Ping { get; }
        public IShareApi Share { get; }
        public IUsersApi Users { get; }

        /// <summary>Erstellt einen eigenen HttpClient mit CookieContainer, ohne Timeout und ohne Cache.</summary>
        public Api(string baseUrl, string username, string password) : this(baseUrl, username,password, CreateDefaultClient(baseUrl), true)
        {
        }

        /// <summary>
        /// Für Plattformen mit eigener Cookie-Verwaltung (z.B. WebAssembly im Browser) oder eigenem
        /// Handler. Der Client muss den Auth-Cookie zwischen Requests behalten.
        /// </summary>
        public Api(string baseUrl, string username, string password, HttpClient client, bool disposeClient = false)
        {
            ArgumentNullException.ThrowIfNull(client);

            BaseUrl = NormalizeBaseUrl(baseUrl);
            Username = username;
            Password = password;
            if (client.BaseAddress == null) client.BaseAddress = new Uri(BaseUrl);

            http = new ApiHttp(client, disposeClient);
            auth = new AuthApi(http);
            BigFile = new BigFileApi(http);
            Config = new ConfigApi(http);
            Files = new FilesApi(http);
            Folders = new FoldersApi(http);
            Ping = new PingApi(http);
            Share = new ShareApi(http);
            Users = new UsersApi(http);
        }

        public async Task LoginAsync(bool keepLoggedIn = false, CancellationToken ct = default)
        {
            LoginBody body = new LoginBody()
            {
                Username = Username,
                Password = Password,
                KeepLoggedIn = keepLoggedIn,
            };

            HttpStatusCode status = await auth.LoginStatusAsync(body, ct).ConfigureAwait(false);
            if (!ApiHttp.IsSuccess(status))
            {
                throw new ApiException(status, $"Login failed: {(int)status} {status}");
            }
        }

        public void Dispose()
        {
            http.Dispose();
        }

        private static HttpClient CreateDefaultClient(string baseUrl)
        {
            HttpClientHandler handler = new HttpClientHandler()
            {
                UseCookies = true,
                CookieContainer = new CookieContainer(),
            };

            HttpClient client = new HttpClient(handler)
            {
                BaseAddress = new Uri(NormalizeBaseUrl(baseUrl)),
                // Das Standard-Timeout von 100 s würde große Up-/Downloads abbrechen.
                // Abgebrochen wird über das CancellationToken.
                Timeout = Timeout.InfiniteTimeSpan,
            };
            client.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue() { NoCache = true };

            return client;
        }

        private static string NormalizeBaseUrl(string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(baseUrl)) throw new ArgumentException("No base url.", nameof(baseUrl));
            return baseUrl.EndsWith("/") ? baseUrl : baseUrl + "/";
        }
    }

    internal sealed class AuthApi : IAuthApi
    {
        private readonly ApiHttp http;

        public AuthApi(ApiHttp http)
        {
            this.http = http;
        }

        public async Task<HttpStatusCode> LoginStatusAsync(LoginBody body, CancellationToken ct)
        {
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "api/auth/login")
            {
                Content = ApiHttp.Json(body),
            })
            using (HttpResponseMessage response = await http.Client.SendAsync(request, ct).ConfigureAwait(false))
            {
                return response.StatusCode;
            }
        }

        public async Task<bool> LoginRawAsync(LoginBody body, CancellationToken ct = default)
        {
            return ApiHttp.IsSuccess(await LoginStatusAsync(body, ct).ConfigureAwait(false));
        }

        public Task LogoutAsync(CancellationToken ct = default)
        {
            return http.SendAsync(HttpMethod.Post, "api/auth/logout", ct);
        }
    }

    internal sealed class ConfigApi : IConfigApi
    {
        private readonly ApiHttp http;

        public ConfigApi(ApiHttp http)
        {
            this.http = http;
        }

        public Task<Config> GetAsync(CancellationToken ct = default)
        {
            return http.SendJsonAsync<Config>(HttpMethod.Get, "api/config", ct);
        }
    }

    internal sealed class PingApi : IPingApi
    {
        private readonly ApiHttp http;

        public PingApi(ApiHttp http)
        {
            this.http = http;
        }

        public Task<string> PingAsync(CancellationToken ct = default)
        {
            return http.SendStringAsync(HttpMethod.Get, "api/ping", ct);
        }

        public Task<string> PingAuthAsync(CancellationToken ct = default)
        {
            return http.SendStringAsync(HttpMethod.Get, "api/ping/auth", ct);
        }
    }

    internal sealed class FilesApi : IFilesApi
    {
        private readonly ApiHttp http;

        public FilesApi(ApiHttp http)
        {
            this.http = http;
        }

        public Task GetAsync(string path, IStreamTarget target, IProgress<long> progress, CancellationToken ct)
        {
            return http.DownloadAsync(ApiHttp.Url("api/files", "path", PathUtils.EncodePath(path)), target, progress, ct);
        }

        public Task DownloadAsync(string path, IStreamTarget target, IProgress<long> progress,
            CancellationToken ct)
        {
            return http.DownloadAsync(ApiHttp.Url("api/files/download", "path", PathUtils.EncodePath(path)),
                target, progress, ct);
        }

        public Task GetThumbnailAsync(string path, IStreamTarget target, int width, CancellationToken ct)
        {
            string url = ApiHttp.Url("api/files/thumbnail",
                "path", PathUtils.EncodePath(path),
                "width", ApiHttp.Number(width));
            return http.DownloadAsync(url, target, null, ct);
        }

        public Task<bool> ExistsAsync(string path, CancellationToken ct)
        {
            return http.SendJsonAsync<bool>(HttpMethod.Get,
                ApiHttp.Url("api/files/exists", "path", PathUtils.EncodePath(path)), ct);
        }

        public Task ExistsManyAsync(FilesExistsManyBody body, Func<FileExistsManyItem, Task> onItemFunc,
            CancellationToken ct)
        {
            return http.SendManyAsync(HttpMethod.Post, "api/files/existsMany", ApiHttp.Json(body), onItemFunc, ct);
        }

        public Task<FileItemInfo> GetInfoAsync(string path, bool withThumbnail, CancellationToken ct)
        {
            string url = ApiHttp.Url("api/files/info",
                "path", PathUtils.EncodePath(path),
                "withThumbnail", withThumbnail ? "true" : null);
            return http.SendJsonAsync<FileItemInfo>(HttpMethod.Get, url, ct);
        }

        public Task GetInfoManyAsync(FilesInfoManyBody body, Func<FileInfoManyItem, Task> onItemFunc,
            CancellationToken ct)
        {
            return http.SendManyAsync(HttpMethod.Post, "api/files/infoMany", ApiHttp.Json(body), onItemFunc, ct);
        }

        public Task<string> GetHashAsync(string path, int partialSize, CancellationToken ct)
        {
            string url = ApiHttp.Url("api/files/hash",
                "path", PathUtils.EncodePath(path),
                "partialSize", partialSize > 0 ? ApiHttp.Number(partialSize) : null);
            return http.SendStringAsync(HttpMethod.Get, url, ct);
        }

        public Task GetHashManyAsync(FilesHashManyBody body, Func<FileHashManyItem, Task> onItemFunc,
            CancellationToken ct)
        {
            return http.SendManyAsync(HttpMethod.Post, "api/files/hashMany", ApiHttp.Json(body), onItemFunc, ct);
        }

        public Task CopyAsync(string srcPath, string destPath, CancellationToken ct)
        {
            string url = ApiHttp.Url("api/files/copy",
                "srcPath", PathUtils.EncodePath(srcPath),
                "destPath", PathUtils.EncodePath(destPath));
            return http.SendAsync(HttpMethod.Post, url, ct);
        }

        public Task MoveAsync(string srcPath, string destPath, CancellationToken ct)
        {
            string url = ApiHttp.Url("api/files/move",
                "srcPath", PathUtils.EncodePath(srcPath),
                "destPath", PathUtils.EncodePath(destPath));
            return http.SendAsync(HttpMethod.Post, url, ct);
        }

        public async Task WriteAsync(string path, IStreamSource content, IProgress<long> progress,
            CancellationToken ct)
        {
            if (content == null) throw new ArgumentNullException(nameof(content));

            string url = ApiHttp.Url("api/files", "path", PathUtils.EncodePath(path));
            using (Stream stream = await content.OpenReadAsync(ct).ConfigureAwait(false))
            {
                await http.UploadMultipartAsync(HttpMethod.Post, url, "FileContent", "file", stream, progress, ct)
                    .ConfigureAwait(false);
            }
        }

        public Task DeleteAsync(string path, CancellationToken ct)
        {
            return http.SendAsync(HttpMethod.Delete, ApiHttp.Url("api/files", "path", PathUtils.EncodePath(path)), ct);
        }
    }

    internal sealed class FoldersApi : IFoldersApi
    {
        private readonly ApiHttp http;

        public FoldersApi(ApiHttp http)
        {
            this.http = http;
        }

        public Task<bool> ExistsAsync(string path, CancellationToken ct)
        {
            return http.SendJsonAsync<bool>(HttpMethod.Get,
                ApiHttp.Url("api/folders/exists", "path", PathUtils.EncodePath(path)), ct);
        }

        public Task<FolderContent> GetContentAsync(string path, FileSystemItemSortType sortType,
            FileSystemItemSortDirection sortDirection, CancellationToken ct)
        {
            string url = ApiHttp.Url("api/folders/content",
                "path", PathUtils.EncodePath(path ?? string.Empty),
                "sortType", sortType.ToString(),
                "sortDirection", sortDirection.ToString());
            return http.SendJsonAsync<FolderContent>(HttpMethod.Get, url, ct);
        }

        public Task<FolderItemInfo> GetInfoAsync(string path, CancellationToken ct)
        {
            return http.SendJsonAsync<FolderItemInfo>(HttpMethod.Get,
                ApiHttp.Url("api/folders/info", "path", PathUtils.EncodePath(path)), ct);
        }

        public Task<FolderItemInfoWithSize> GetInfoWithSizeAsync(string path, CancellationToken ct)
        {
            return http.SendJsonAsync<FolderItemInfoWithSize>(HttpMethod.Get,
                ApiHttp.Url("api/folders/infoWithSize", "path", PathUtils.EncodePath(path)), ct);
        }

        public Task<FolderItemInfo> CreateAsync(string path, CancellationToken ct)
        {
            return http.SendJsonAsync<FolderItemInfo>(HttpMethod.Post,
                ApiHttp.Url("api/folders", "path", PathUtils.EncodePath(path)), ct);
        }

        public Task DownloadZipAsync(string path, IStreamTarget target, IProgress<long> progress,
            CancellationToken ct)
        {
            return http.DownloadAsync(ApiHttp.Url("api/folders/zip", "path", PathUtils.EncodePath(path)),
                target, progress, ct);
        }

        public Task DeleteAsync(string path, bool recursive, CancellationToken ct)
        {
            string url = ApiHttp.Url("api/folders",
                "path", PathUtils.EncodePath(path),
                "recursive", recursive ? "true" : "false");
            return http.SendAsync(HttpMethod.Delete, url, ct);
        }

        public Task<FolderChangeResult> GetFolderChangesAsync(string path, DateTime since, int page, int pageSize,
            CancellationToken ct)
        {
            return http.SendJsonAsync<FolderChangeResult>(HttpMethod.Get,
                ChangesUrl("api/folders/folderChanges", path, since, page, pageSize), ct);
        }

        public Task<FileChangeResult> GetFileChangesAsync(string path, DateTime since, int page, int pageSize,
            CancellationToken ct)
        {
            return http.SendJsonAsync<FileChangeResult>(HttpMethod.Get,
                ChangesUrl("api/folders/fileChanges", path, since, page, pageSize), ct);
        }

        private static string ChangesUrl(string route, string path, DateTime since, int page, int pageSize)
        {
            return ApiHttp.Url(route,
                "path", PathUtils.EncodePath(path),
                "since", since.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                "page", ApiHttp.Number(page),
                "pageSize", ApiHttp.Number(pageSize));
        }
    }

    internal sealed class BigFileApi : IBigFileApi
    {
        private readonly ApiHttp http;

        public BigFileApi(ApiHttp http)
        {
            this.http = http;
        }

        public async Task<Guid> StartAsync(string path, CancellationToken ct)
        {
            // Der Server liefert die UUID als reinen Text (text/plain).
            string text = await http.SendStringAsync(HttpMethod.Post,
                ApiHttp.Url("api/bigFile/start", "path", PathUtils.EncodePath(path)), ct).ConfigureAwait(false);

            Guid uuid;
            if (!Guid.TryParse(text.Trim().Trim('"'), out uuid))
            {
                throw new ApiException(HttpStatusCode.OK, "Start big file upload returned no uuid.", text);
            }

            return uuid;
        }

        public Task AppendAsync(Guid uuid, Stream partialFile, CancellationToken ct)
        {
            return http.UploadMultipartAsync(HttpMethod.Post, $"api/bigFile/{ApiHttp.Id(uuid)}/append",
                "PartialFile", "file.part", partialFile, null, ct);
        }

        public Task FinishAsync(Guid uuid, CancellationToken ct)
        {
            return http.SendAsync(HttpMethod.Put, $"api/bigFile/{ApiHttp.Id(uuid)}/finish", ct);
        }

        public Task CancelAsync(Guid uuid, CancellationToken ct)
        {
            return http.SendAsync(HttpMethod.Delete, $"api/bigFile/{ApiHttp.Id(uuid)}", ct);
        }
    }

    internal sealed class ShareApi : IShareApi
    {
        private readonly ApiHttp http;

        public ShareApi(ApiHttp http)
        {
            this.http = http;
        }

        public Task<FileItem> AddFileAsync(AddFileShareBody body, CancellationToken ct)
        {
            return http.SendJsonAsync<FileItem>(HttpMethod.Post, "api/share/file", ct, ApiHttp.Json(body));
        }

        public async Task<IReadOnlyList<ShareItem>> GetFilesAsync(CancellationToken ct)
        {
            return await http.SendJsonAsync<ShareItem[]>(HttpMethod.Get, "api/share/files", ct)
                .ConfigureAwait(false);
        }

        public Task<ShareItem> GetFileAsync(Guid uuid, CancellationToken ct)
        {
            return http.SendJsonAsync<ShareItem>(HttpMethod.Get, $"api/share/file/{ApiHttp.Id(uuid)}", ct);
        }

        public Task<FileItem> EditFileAsync(Guid uuid, EditFileSystemItemShareBody body, CancellationToken ct)
        {
            return http.SendJsonAsync<FileItem>(HttpMethod.Put, $"api/share/file/{ApiHttp.Id(uuid)}", ct,
                ApiHttp.Json(body));
        }

        public Task DeleteFileAsync(Guid uuid, CancellationToken ct)
        {
            return http.SendAsync(HttpMethod.Delete, $"api/share/file/{ApiHttp.Id(uuid)}", ct);
        }

        public Task<FolderItem> AddFolderAsync(AddFolderShareBody body, CancellationToken ct)
        {
            return http.SendJsonAsync<FolderItem>(HttpMethod.Post, "api/share/folder", ct, ApiHttp.Json(body));
        }

        public async Task<IReadOnlyList<ShareItem>> GetFoldersAsync(CancellationToken ct)
        {
            return await http.SendJsonAsync<ShareItem[]>(HttpMethod.Get, "api/share/folders", ct)
                .ConfigureAwait(false);
        }

        public Task<ShareItem> GetFolderAsync(Guid uuid, CancellationToken ct)
        {
            return http.SendJsonAsync<ShareItem>(HttpMethod.Get, $"api/share/folder/{ApiHttp.Id(uuid)}", ct);
        }

        public Task<FolderItem> EditFolderAsync(Guid uuid, EditFileSystemItemShareBody body, CancellationToken ct)
        {
            return http.SendJsonAsync<FolderItem>(HttpMethod.Put, $"api/share/folder/{ApiHttp.Id(uuid)}", ct,
                ApiHttp.Json(body));
        }

        public Task DeleteFolderAsync(Guid uuid, CancellationToken ct)
        {
            return http.SendAsync(HttpMethod.Delete, $"api/share/folder/{ApiHttp.Id(uuid)}", ct);
        }
    }

    internal sealed class UsersApi : IUsersApi
    {
        private readonly ApiHttp http;

        public UsersApi(ApiHttp http)
        {
            this.http = http;
        }

        public Task<MeUser> GetMeAsync(CancellationToken ct)
        {
            return http.SendJsonAsync<MeUser>(HttpMethod.Get, "api/users/me", ct);
        }

        public Task ChangePasswordAsync(ChangePasswordBody body, CancellationToken ct)
        {
            return http.SendAsync(HttpMethod.Put, "api/users/changePassword", ct, ApiHttp.Json(body));
        }

        public async Task<IReadOnlyList<OverviewUser>> GetOverviewAsync(
            CancellationToken ct)
        {
            return await http.SendJsonAsync<OverviewUser[]>(HttpMethod.Get, "api/users/overview", ct)
                .ConfigureAwait(false);
        }

        public Task DeleteAsync(string id, CancellationToken ct)
        {
            return http.SendAsync(HttpMethod.Delete, "api/users/" + Uri.EscapeDataString(id), ct);
        }

        public async Task<IReadOnlyList<Role>> GetRolesAsync(CancellationToken ct)
        {
            return await http.SendJsonAsync<Role[]>(HttpMethod.Get, "api/users/roles", ct).ConfigureAwait(false);
        }

        public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct)
        {
            return await http.SendJsonAsync<User[]>(HttpMethod.Get, "api/users/all", ct).ConfigureAwait(false);
        }

        public Task AddAsync(AddUserBody body, CancellationToken ct)
        {
            return http.SendAsync(HttpMethod.Post, "api/users/add", ct, ApiHttp.Json(body));
        }
    }

    /// <summary>Gemeinsame HTTP-Logik aller Sub-APIs.</summary>
    internal sealed class ApiHttp : IDisposable
    {
        private static readonly JsonSerializerOptions ReadOptions = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
        };

        private readonly bool disposeClient;

        public HttpClient Client { get; }

        public ApiHttp(HttpClient client, bool disposeClient)
        {
            Client = client;
            this.disposeClient = disposeClient;
        }

        public static bool IsSuccess(HttpStatusCode status)
        {
            return (int)status >= 200 && (int)status <= 299;
        }

        public static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

        public static string Id(Guid uuid) => uuid.ToString("D");

        public static StringContent Json<T>(T body)
        {
            return new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        }

        /// <summary>Baut eine relative URL. Paare mit Wert null werden weggelassen.</summary>
        public static string Url(string path, params string[] keyValues)
        {
            if (keyValues.Length % 2 != 0) throw new ArgumentException("Key without value.", nameof(keyValues));

            StringBuilder builder = new StringBuilder(path);
            bool first = true;

            for (int i = 0; i < keyValues.Length; i += 2)
            {
                if (keyValues[i + 1] == null) continue;

                builder.Append(first ? '?' : '&');
                builder.Append(Uri.EscapeDataString(keyValues[i]));
                builder.Append('=');
                builder.Append(Uri.EscapeDataString(keyValues[i + 1]));
                first = false;
            }

            return builder.ToString();
        }

        public async Task SendAsync(HttpMethod method, string url, CancellationToken ct,
            HttpContent content = null)
        {
            using (HttpRequestMessage request = new HttpRequestMessage(method, url) { Content = content })
            using (HttpResponseMessage response = await Client.SendAsync(request, ct).ConfigureAwait(false))
            {
                await EnsureSuccessAsync(response).ConfigureAwait(false);
            }
        }

        public async Task<T> SendJsonAsync<T>(HttpMethod method, string url, CancellationToken ct,
            HttpContent content = null)
        {
            string text;

            using (HttpRequestMessage request = new HttpRequestMessage(method, url) { Content = content })
            using (HttpResponseMessage response = await Client.SendAsync(request, ct).ConfigureAwait(false))
            {
                await EnsureSuccessAsync(response).ConfigureAwait(false);

                string mediaType = response.Content.Headers.ContentType?.MediaType;
                if (mediaType != "application/json")
                {
                    throw new ApiException(response.StatusCode, "No json response.");
                }

                text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }

            T result = JsonSerializer.Deserialize<T>(text, ReadOptions);
            if (result == null) throw new ApiException(HttpStatusCode.OK, "Empty json response.", text);

            return result;
        }

        public async Task<string> SendStringAsync(HttpMethod method, string url, CancellationToken ct,
            HttpContent content = null)
        {
            using (HttpRequestMessage request = new HttpRequestMessage(method, url) { Content = content })
            using (HttpResponseMessage response = await Client.SendAsync(request, ct).ConfigureAwait(false))
            {
                await EnsureSuccessAsync(response).ConfigureAwait(false);
                return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
        }

        public async Task DownloadAsync(string url, IStreamTarget target, IProgress<long> progress,
            CancellationToken ct)
        {
            ArgumentNullException.ThrowIfNull(target);

            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url);
            using HttpResponseMessage response = await Client
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            await EnsureSuccessAsync(response).ConfigureAwait(false);

            // Das Ziel wird erst geöffnet, wenn der Server erfolgreich geantwortet hat.
            await using Stream source = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
            await using Stream destination = await target.OpenWriteAsync(ct).ConfigureAwait(false);
            byte[] buffer = new byte[81920];
            long total = 0;

            while (true)
            {
                int read = await source.ReadAsync(buffer, ct).ConfigureAwait(false);
                if (read == 0) break;

                await destination.WriteAsync(buffer, 0, read, ct).ConfigureAwait(false);
                total += read;
                progress?.Report(total);
            }

            await destination.FlushAsync(ct).ConfigureAwait(false);
        }

        public async Task UploadMultipartAsync(HttpMethod method, string url, string fieldName, string fileName,
            Stream stream, IProgress<long> progress, CancellationToken ct)
        {
            ArgumentNullException.ThrowIfNull(stream);

            Stream content = progress == null ? stream : new ProgressReadStream(stream, progress);

            // Das Dispose der Form disposed den StreamContent und damit den Stream.
            using MultipartFormDataContent form = new MultipartFormDataContent();
            form.Add(new StreamContent(content), fieldName, fileName);
            await SendAsync(method, url, ct, form).ConfigureAwait(false);
        }

        /// <summary>
        /// Liest die vom Server aneinandergehängten JSON-Objekte (ohne Trennzeichen) und ruft den Callback
        /// für jedes Objekt auf, sobald es komplett angekommen ist.
        /// </summary>
        public async Task SendManyAsync<TItem>(HttpMethod method, string url, HttpContent content,
            Func<TItem, Task> onItemFunc, CancellationToken ct)
        {
            if (onItemFunc == null) throw new ArgumentNullException(nameof(onItemFunc));

            using (HttpRequestMessage request = new HttpRequestMessage(method, url) { Content = content })
            using (HttpResponseMessage response = await Client
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
            {
                await EnsureSuccessAsync(response).ConfigureAwait(false);

                using (Stream stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                {
                    await ReadJsonObjectsAsync(stream, onItemFunc, ct).ConfigureAwait(false);
                }
            }
        }

        // Zählt Klammern auf Byte-Ebene (Strings und Escapes beachtet). Das ist UTF-8-sicher, weil die
        // Zeichen { } " \ nie als Teil eines Multibyte-Zeichens vorkommen. Dekodiert wird erst pro
        // vollständigem Objekt, nie mitten in einem Zeichen.
        private static async Task ReadJsonObjectsAsync<TItem>(Stream stream, Func<TItem, Task> onItemFunc,
            CancellationToken ct)
        {
            byte[] buffer = new byte[8192];
            MemoryStream current = new MemoryStream();
            int depth = 0;
            bool inString = false;
            bool escaped = false;

            while (true)
            {
                int read = await stream.ReadAsync(buffer, 0, buffer.Length, ct).ConfigureAwait(false);
                if (read == 0) break;

                for (int i = 0; i < read; i++)
                {
                    byte b = buffer[i];

                    if (depth == 0)
                    {
                        if (b != (byte)'{') continue;

                        depth = 1;
                        inString = false;
                        escaped = false;
                        current.SetLength(0);
                        current.WriteByte(b);
                        continue;
                    }

                    current.WriteByte(b);

                    if (inString)
                    {
                        if (escaped) escaped = false;
                        else if (b == (byte)'\\') escaped = true;
                        else if (b == (byte)'"') inString = false;
                    }
                    else if (b == (byte)'"') inString = true;
                    else if (b == (byte)'{') depth++;
                    else if (b == (byte)'}')
                    {
                        depth--;
                        if (depth > 0) continue;

                        string json = Encoding.UTF8.GetString(current.GetBuffer(), 0, (int)current.Length);
                        TItem item = JsonSerializer.Deserialize<TItem>(json, ReadOptions);
                        if (item != null) await onItemFunc(item).ConfigureAwait(false);
                    }
                }
            }

            if (depth != 0) throw new InvalidDataException("Response ended inside of a json object.");
        }

        private static async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;

            string body = null;
            try
            {
                body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            catch
            {
                // Der Body ist nur ein Zusatz für die Exception.
            }

            throw new ApiException(response.StatusCode,
                $"Request failed: {(int)response.StatusCode} {response.ReasonPhrase}", body);
        }

        public void Dispose()
        {
            if (disposeClient) Client.Dispose();
        }
    }

    /// <summary>Meldet gelesene Bytes, bleibt aber seekbar (damit StreamContent die Länge kennt).</summary>
    internal sealed class ProgressReadStream : Stream
    {
        private readonly Stream inner;
        private readonly IProgress<long> progress;
        private long total;

        public ProgressReadStream(Stream inner, IProgress<long> progress)
        {
            this.inner = inner;
            this.progress = progress;
        }

        public override bool CanRead => inner.CanRead;
        public override bool CanSeek => inner.CanSeek;
        public override bool CanWrite => false;
        public override long Length => inner.Length;

        public override long Position
        {
            get => inner.Position;
            set => inner.Position = value;
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            int read = inner.Read(buffer, offset, count);
            Report(read);
            return read;
        }

        public override async Task<int> ReadAsync(byte[] buffer, int offset, int count,
            CancellationToken cancellationToken)
        {
            int read = await inner.ReadAsync(buffer, offset, count, cancellationToken).ConfigureAwait(false);
            Report(read);
            return read;
        }

        private void Report(int read)
        {
            if (read <= 0) return;

            total = inner.CanSeek ? inner.Position : total + read;
            progress.Report(total);
        }

        public override void Flush()
        {
        }

        public override long Seek(long offset, SeekOrigin origin) => inner.Seek(offset, origin);

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing) inner.Dispose();
            base.Dispose(disposing);
        }
    }
}