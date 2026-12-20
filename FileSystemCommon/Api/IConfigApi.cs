using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.Configuration;

namespace FileSystemCommon.Api
{
    public interface IConfigApi
    {
        /// <summary>GET api/Config</summary>
        Task<Config> GetAsync(CancellationToken ct = default);
    }
}