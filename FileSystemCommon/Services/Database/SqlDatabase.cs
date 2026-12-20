namespace FileSystemCommon.Services.Database;

public class SqlDatabase : IDatabase
{
    private readonly ISqlExecuteService sqlExecuteService;

    public SqlDatabase(ISqlExecuteService sqlExecuteService, IServersRepo servers, ISyncPairsRepo syncPairs)
    {
        this.sqlExecuteService = sqlExecuteService;
        Servers = servers;
        SyncPairs = syncPairs;
    }

    public IServersRepo Servers { get; }
    public ISyncPairsRepo SyncPairs { get; }

    public void Dispose()
    {
        sqlExecuteService.Dispose();
    }
}