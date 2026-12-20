using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.Configuration;

namespace FileSystemCommon.Api;

internal sealed class ConfigApi(ApiHttp http) : IConfigApi
{
    public Task<Config> GetAsync(CancellationToken ct = default)
    {
        return http.SendJsonAsync<Config>(HttpMethod.Get, "api/config", ct);
    }
}