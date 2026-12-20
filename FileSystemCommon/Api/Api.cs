using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.Auth;

namespace FileSystemCommon.Api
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
        public Api(string baseUrl, string username, string password) : this(baseUrl, username, password,
            CreateDefaultClient(baseUrl), true)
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
}