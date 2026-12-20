using System;

namespace FileSystemCommon.Services.Database;

public interface IDatabase: IDisposable
{
    public IServersRepo Servers { get; }
    
    public ISyncPairsRepo  SyncPairs { get; }
}