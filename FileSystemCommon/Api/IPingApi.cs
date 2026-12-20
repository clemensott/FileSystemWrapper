using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api
{
    public interface IPingApi
    {
        /// <summary>GET api/Ping (ohne Login). Liefert "Success".</summary>
        Task<string> PingAsync(CancellationToken ct = default);

        /// <summary>GET api/Ping/auth (mit Login). Liefert "Success".</summary>
        Task<string> PingAuthAsync(CancellationToken ct = default);
    }
}