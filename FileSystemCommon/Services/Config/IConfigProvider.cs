using System.Threading.Tasks;

namespace FileSystemCommon.Services.Config;

public interface IConfigProvider
{
    Task<string> GetConnectionStringAsync();
}