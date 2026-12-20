using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models;
using FileSystemCommon.Api.Models.Users;

namespace FileSystemCommon.Api
{
    /// <summary>UsersController</summary>
    public interface IUsersApi
    {
        /// <summary>GET api/Users/me</summary>
        Task<MeUser> GetMeAsync(CancellationToken ct = default);

        /// <summary>PUT api/Users/changePassword</summary>
        Task ChangePasswordAsync(ChangePasswordBody body, CancellationToken ct = default);

        /// <summary>GET api/Users/overview (Policy: Users.GetAllOverviewUsers)</summary>
        Task<IReadOnlyList<OverviewUser>> GetOverviewAsync(CancellationToken ct = default);

        /// <summary>DELETE api/Users/{id} (Policy: Users.DeleteUser)</summary>
        Task DeleteAsync(string id, CancellationToken ct = default);

        /// <summary>GET api/Users/roles (Policy: Users.GetAllRoles)</summary>
        Task<IReadOnlyList<Role>> GetRolesAsync(CancellationToken ct = default);

        /// <summary>GET api/Users/all (Policy: Users.GetAllUsers)</summary>
        Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default);

        /// <summary>POST api/Users/add (Policy: Users.PostUser)</summary>
        Task AddAsync(AddUserBody body, CancellationToken ct = default);
    }
}