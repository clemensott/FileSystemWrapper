using FileSystemCommon.Api;
using FileSystemCommon.Services.Database.Models;

namespace FileSystemCommon.Services.Api;

public class ApiFactory: IApiFactory
{
    public IApi Create(ServerModel server)
    {
        return new FileSystemCommon.Api.Api(server.BaseUrl, server.Username, server.Password);
    }
}