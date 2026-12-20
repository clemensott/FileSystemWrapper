using System.Collections.Generic;
using System.Threading.Tasks;
using FileSystemCommon.Services.Database.Models;

namespace FileSystemCommon.Services.Database;

public interface ISyncPairsRepo
{
    Task Initialize();
    
    Task<IList<SyncPairModel>> GetSyncPairs();
    
    Task AddSyncPair(SyncPairModel syncPair);
    
    Task SetSyncPair(SyncPairModel syncPair);
    
    Task RemoveSyncPair(int id);
    
    Task<IList<SyncPairRunModel>> GetSyncPairRuns(int[] ids);
    
    Task AddSyncPairRun(SyncPairRunModel syncPairRunModel);
    
    Task RemoveSyncPairRun(int id);
    
    Task<int> GetNextSyncPairRunId();
    
    Task ResetSyncPairRun(int id);
    
    Task<SyncPairResultModel>  GetSyncPairResult(int id);
    
    Task SetSyncPairResult(int syncPairId, IList<SyncPairResultFile> files);
}