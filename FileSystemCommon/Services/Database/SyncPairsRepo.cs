using System.Collections.Generic;
using System.Threading.Tasks;
using FileSystemCommon.Services.Database.Models;

namespace FileSystemCommon.Services.Database;

public class SyncPairsRepo(ISqlExecuteService sqlExecuteService) : ISyncPairsRepo
{
    public async Task Initialize()
    {
        return;
        const string sql =
            """
                CREATE TABLE IF NOT EXISTS sync_pair_results (
                    id                      INTEGER PRIMARY KEY AUTOINCREMENT,
                    created                 TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS sync_pair_result_files (
                    id                      INTEGER PRIMARY KEY AUTOINCREMENT,
                    sync_pair_result_id     INTEGER NOT NULL REFERENCES sync_pair_results(id),
                    relative_path           TEXT NOT NULL,
                    local_compare_value     TEXT NOT NULL,
                    server_compare_value    TEXT NOT NULL,
                    created                 TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    UNIQUE(sync_pair_result_id, relative_path)
                );

                CREATE TABLE IF NOT EXISTS sync_pair_runs (
                    id                                  INTEGER PRIMARY KEY AUTOINCREMENT,
                    with_sub_folders                    INTEGER NOT NULL,
                    is_test_run                         INTEGER NOT NULL,
                    requested_cancel                    INTEGER NOT NULL,
                    mode                                INTEGER NOT NULL,
                    compare_type                        INTEGER NOT NULL,
                    conflict_handling_type              INTEGER NOT NULL,
                    name                                TEXT NOT NULL,
                    local_folder_token                  TEXT NOT NULL,
                    local_folder_path                   TEXT,
                    server_name_path                    TEXT NOT NULL,
                    server_path                         TEXT NOT NULL,
                    allow_list                          TEXT NOT NULL,
                    deny_list                           TEXT NOT NULL,
                    api_base_url                        TEXT NOT NULL,
                    state                               INTEGER NOT NULL,
                    current_count                       INTEGER NOT NULL,
                    all_files_count                     INTEGER NOT NULL,
                    compared_files_count                INTEGER NOT NULL,
                    equal_files_count                   INTEGER NOT NULL,
                    conflict_files_count                INTEGER NOT NULL,
                    copied_local_files_count            INTEGER NOT NULL,
                    copied_server_files_count           INTEGER NOT NULL,
                    deleted_local_files_count           INTEGER NOT NULL,
                    deleted_server_files_count          INTEGER NOT NULL,
                    error_files_count                   INTEGER NOT NULL,
                    ignore_files_count                  INTEGER NOT NULL,
                    current_query_folder_rel_path       TEXT,
                    current_copy_to_local_rel_path      TEXT,
                    current_copy_to_server_rel_path     TEXT,
                    current_delete_from_server_rel_path TEXT,
                    current_delete_from_local_rel_path  TEXT,
                    created                             TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS sync_pair_run_files (
                    id                  INTEGER PRIMARY KEY AUTOINCREMENT,
                    sync_pair_run_id    INTEGER NOT NULL REFERENCES sync_pair_runs(id),
                    relative_path       TEXT NOT NULL,
                    type                INTEGER NOT NULL,
                    name                TEXT NOT NULL,
                    error_message       TEXT,
                    error_stackstrace   TEXT,
                    error_exception     TEXT,
                    created             TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    UNIQUE(sync_pair_run_id, relative_path)
                );

                CREATE TABLE IF NOT EXISTS sync_pairs (
                    id                          INTEGER PRIMARY KEY AUTOINCREMENT,
                    server_id                   INTEGER NOT NULL REFERENCES servers(id),
                    current_sync_pair_run_id    INTEGER REFERENCES sync_pair_runs(id),
                    last_sync_pair_result_id    INTEGER REFERENCES sync_pair_results(id),
                    local_folder_token          TEXT NOT NULL,
                    name                        TEXT NOT NULL,
                    server_path                 TEXT NOT NULL,
                    with_subfolders             INTEGER NOT NULL,
                    mode                        INTEGER NOT NULL,
                    compare_type                INTEGER NOT NULL,
                    conflict_handling_type      INTEGER NOT NULL,
                    allow_list                  TEXT NOT NULL,
                    deny_list                   TEXT NOT NULL,
                    created                     TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    UNIQUE(server_id, name)
                );
            """;

        await sqlExecuteService.ExecuteNonQueryAsync(sql);
    }

    public Task<IList<SyncPairModel>> GetSyncPairs()
    {
        throw new System.NotImplementedException();
    }

    public Task AddSyncPair(SyncPairModel syncPair)
    {
        throw new System.NotImplementedException();
    }

    public Task SetSyncPair(SyncPairModel syncPair)
    {
        throw new System.NotImplementedException();
    }

    public Task RemoveSyncPair(int id)
    {
        throw new System.NotImplementedException();
    }

    public Task<IList<SyncPairRunModel>> GetSyncPairRuns(int[] ids)
    {
        throw new System.NotImplementedException();
    }

    public Task AddSyncPairRun(SyncPairRunModel syncPairRunModel)
    {
        throw new System.NotImplementedException();
    }

    public Task RemoveSyncPairRun(int id)
    {
        throw new System.NotImplementedException();
    }

    public Task<int> GetNextSyncPairRunId()
    {
        throw new System.NotImplementedException();
    }

    public Task ResetSyncPairRun(int id)
    {
        throw new System.NotImplementedException();
    }

    public Task<SyncPairResultModel> GetSyncPairResult(int id)
    {
        throw new System.NotImplementedException();
    }

    public Task SetSyncPairResult(int syncPairId, IList<SyncPairResultFile> files)
    {
        throw new System.NotImplementedException();
    }
}