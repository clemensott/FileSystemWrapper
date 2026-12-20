using System;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api
{
    public interface IApi: IDisposable
    {
        /// <summary>Basis-URL des Servers (mit abschließendem Slash), z.B. für Log-Ausgaben.</summary>
        string BaseUrl { get; }

        IAuthApi Auth { get; }
        IBigFileApi BigFile { get; }
        IConfigApi Config { get; }
        IFilesApi Files { get; }
        IFoldersApi Folders { get; }
        IPingApi Ping { get; }
        IShareApi Share { get; }
        IUsersApi Users { get; }

        /// <summary>
        /// POST api/Auth/login. Hält den Auth-Cookie für alle folgenden Aufrufe.
        /// Wirft eine <see cref="ApiException"/>, wenn der Login fehlschlägt (Rohvariante: <see cref="IAuthApi.LoginRawAsync"/>).
        /// </summary>
        Task LoginAsync(bool keepLoggedIn = false, CancellationToken ct = default);
    }
}