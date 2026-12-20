namespace FileSystemCommon.Services.Database;

public class WebDatabase:IDatabase
{
    public IServersRepo Servers { get; }
    public ISyncPairsRepo SyncPairs { get; }
 
    public void Dispose()
    {
    }
}