using FileSystemCommon.Api;
using FileSystemCommon.Services.Database.Models;

namespace FileSystemCommon.Services.Api;

public interface IApiFactory
{
    IApi Create(ServerModel server);
}