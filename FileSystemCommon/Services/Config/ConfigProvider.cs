using System.IO;
using System.Threading.Tasks;

namespace FileSystemCommon.Services.Config;

public class ConfigProvider : IConfigProvider
{
    private const string FILENAME = "./data.db";

    public Task<string> GetConnectionStringAsync()
    {
        if (!File.Exists(FILENAME)) File.Create(FILENAME);
        return Task.FromResult($"Filename={FILENAME}");
    }
}