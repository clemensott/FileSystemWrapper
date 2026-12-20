using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models;
using FileSystemCommon.Api.Models.Users;

namespace FileSystemCommon.Api;

internal sealed class UsersApi(ApiHttp http) : IUsersApi
{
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