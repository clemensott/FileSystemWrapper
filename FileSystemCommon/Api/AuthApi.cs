using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.Auth;

namespace FileSystemCommon.Api;

internal sealed class AuthApi(ApiHttp http) : IAuthApi
{
    public async Task<HttpStatusCode> LoginStatusAsync(LoginBody body, CancellationToken ct)
    {
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "api/auth/login");
        request.Content = ApiHttp.Json(body);
        using HttpResponseMessage response = await http.Client.SendAsync(request, ct).ConfigureAwait(false);
        return response.StatusCode;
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