using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api;

internal sealed class PingApi(ApiHttp http) : IPingApi
{
    public Task<string> PingAsync(CancellationToken ct = default)
    {
        return http.SendStringAsync(HttpMethod.Get, "api/ping", ct);
    }

    public Task<string> PingAuthAsync(CancellationToken ct = default)
    {
        return http.SendStringAsync(HttpMethod.Get, "api/ping/auth", ct);
    }
}