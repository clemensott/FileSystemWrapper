using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using FileSystemCommon.Services.Database.Models;

namespace FileSystemCommon.Services.Database;

public class ServersRepo(ISqlExecuteService sqlExecuteService) : IServersRepo
{
    public async Task Initialize()
    {
        const string sql =
            """
            CREATE TABLE IF NOT EXISTS servers (
                id                      INTEGER PRIMARY KEY AUTOINCREMENT,
                is_selected             INTEGER NOT NULL DEFAULT false,
                name                    TEXT NOT NULL,
                base_url                TEXT NOT NULL,
                username                TEXT NOT NULL,
                password                TEXT NOT NULL,
                current_folder_path     TEXT,
                created                 TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            """;

        await sqlExecuteService.ExecuteNonQueryAsync(sql);
    }

    private static ServerModel CreateServerModel(DbDataReader reader)
    {
        return new ServerModel((int)reader.GetInt64("id"), reader.GetString("name"), reader.GetString("base_url"),
            reader.GetString("username"), reader.GetString("password"));
    }

    public Task<IList<ServerModel>> GetServers()
    {
        const string sql =
            """
            SELECT id, name, base_url, username, password
            FROM servers;
            """;

        return sqlExecuteService.ExecuteReadAllAsync(CreateServerModel, sql);
    }

    public async Task<int?> GetSelectedServerId()
    {
        const string sql =
            """
            SELECT id
            FROM servers
            WHERE is_selected
            LIMIT 1;
            """;

        object? currentServerId = await sqlExecuteService.ExecuteScalarAsync(sql);
        return currentServerId is null or DBNull ? null : (int)(long)currentServerId;
    }

    public async Task SetSelectedServerId(int? serverId)
    {
        const string sql =
            """
            UPDATE servers
            SET is_selected = 0
            WHERE is_selected;

            UPDATE servers
            SET is_selected = 1
            WHERE id = @serverId;
            """;
        IEnumerable<KeyValuePair<string, object>> parameters = parameters = new KeyValuePair<string, object>[]
        {
            SqlDatabaseExtensions.CreateParam("serverId", serverId),
        };

        await sqlExecuteService.ExecuteNonQueryAsync(sql, parameters);
    }

    public async Task<int> AddServer(ServerModel server)
    {
        const string sql =
            """
            INSERT INTO servers (name, base_url, username, password)
            VALUES (@name, @baseUrl, @username, @password);

            SELECT last_insert_rowid();
            """;

        IEnumerable<KeyValuePair<string, object>> parameters = new KeyValuePair<string, object>[]
        {
            SqlDatabaseExtensions.CreateParam("name", server.Name),
            SqlDatabaseExtensions.CreateParam("baseUrl", server.BaseUrl),
            SqlDatabaseExtensions.CreateParam("username", server.Username),
            SqlDatabaseExtensions.CreateParam("password", server.Password),
        };

        long serverId = await sqlExecuteService.ExecuteScalarAsync<long>(sql, parameters);
        return (int)serverId;
    }

    public async Task SetServer(ServerModel server)
    {
        const string sql =
            """
            UPDATE servers
            SET name = @name,
                base_url = @baseUrl,
                username = @username,
                password = @password
            WHERE id = @id;
            """;

        IEnumerable<KeyValuePair<string, object>> parameters = new KeyValuePair<string, object>[]
        {
            SqlDatabaseExtensions.CreateParam("id", (long)server.Id),
            SqlDatabaseExtensions.CreateParam("name", server.Name),
            SqlDatabaseExtensions.CreateParam("baseUrl", server.BaseUrl),
            SqlDatabaseExtensions.CreateParam("username", server.Username),
            SqlDatabaseExtensions.CreateParam("password", server.Password),
        };

        await sqlExecuteService.ExecuteNonQueryAsync(sql, parameters);
    }

    public async Task RemoveServer(int serverId)
    {
        // IList<int> syncPairRunIdsToDelete = await SelectCurrentSyncPairRunIds(server.Id);
        // IList<int> syncPairResultIdsToDelete = await SelectLastSyncPairResultIds(server.Id);

        // string syncPairRunIdsValues = string.Concat(syncPairRunIdsToDelete.Select((_, i) => $"@runId{i},"));
        // string syncPairResultIdsValues = string.Concat(syncPairResultIdsToDelete.Select((_, i) => $"@resultId{i},"));

        // string sql = $@"
        //         DELETE FROM sync_pairs WHERE server_id = @serverId;
        //         DELETE FROM sync_pair_result_files WHERE sync_pair_result_id IN ({syncPairResultIdsValues}0);
        //         DELETE FROM sync_pair_results WHERE id IN ({syncPairResultIdsValues}0);
        //         DELETE FROM sync_pair_run_files WHERE sync_pair_run_id IN ({syncPairRunIdsValues}0);
        //         DELETE FROM sync_pair_runs WHERE id IN ({syncPairRunIdsValues}0);
        //         DELETE FROM servers WHERE id = @serverId;
        //     ";
        string sql =
            """
            DELETE FROM servers WHERE id = @serverId;
            """;

        IEnumerable<KeyValuePair<string, object>> parameters = new KeyValuePair<string, object>[]
            {
                SqlDatabaseExtensions.CreateParam("serverId", serverId),
            }
            // .Concat(syncPairRunIdsToDelete.Select((id, i) => SqlDatabaseExtensions.CreateParam($"runId{i}", (long)id)))
            // .Concat(syncPairResultIdsToDelete.Select((id, i) => SqlDatabaseExtensions.CreateParam($"resultId{i}", (long)id)))
            ;

        await sqlExecuteService.ExecuteNonQueryAsync(sql, parameters);
    }
}