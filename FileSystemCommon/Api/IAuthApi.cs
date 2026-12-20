using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.Auth;

namespace FileSystemCommon.Api
{
    public interface IAuthApi
    {
        /// <summary>POST api/Auth/login. true = 200 OK, false = 400 BadRequest (falsche Daten).</summary>
        Task<bool> LoginRawAsync(LoginBody body, CancellationToken ct = default);

        /// <summary>POST api/Auth/logout</summary>
        Task LogoutAsync(CancellationToken ct = default);
    }
}