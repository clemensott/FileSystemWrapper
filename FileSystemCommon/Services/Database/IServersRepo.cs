using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FileSystemCommon.Services.Database.Models;

namespace FileSystemCommon.Services.Database;

public interface IServersRepo
{
    Task Initialize();
    
    Task<IList<ServerModel>> GetServers();
    
    Task<int?> GetSelectedServerId();
    
    Task SetSelectedServerId(int? serverId);
    
    Task<int> AddServer(ServerModel server);
    
    Task SetServer(ServerModel server);
    
    Task RemoveServer(int serverId);
}