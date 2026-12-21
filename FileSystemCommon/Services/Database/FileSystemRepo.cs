using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Content;

namespace FileSystemCommon.Services.Database;

public class FileSystemRepo(ISqlExecuteService sqlExecuteService) : IFileSystemRepo
{
    public async Task Initialize()
    {
        const string sql =
            """
            CREATE TABLE IF NOT EXISTS servers_folders
            (
                id                INTEGER PRIMARY KEY AUTOINCREMENT,
                server_id         INTEGER NOT NULL REFERENCES servers (id),
                folder_path       TEXT    NOT NULL,
                sort_by_type      INTEGER NULL,
                sort_by_direction INTEGER NULL,
                created           TEXT    NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            """;

        await sqlExecuteService.ExecuteNonQueryAsync(sql);
    }

    public Task<string?> GetCurrentFolderPath(int serverId)
    {
        const string sql =
            """
            SELECT current_folder_path
            FROM servers
            WHERE id = @id
            LIMIT 1;
            """;

        IEnumerable<KeyValuePair<string, object?>> parameters = new KeyValuePair<string, object?>[]
        {
            SqlDatabaseExtensions.CreateParam("id", serverId),
        };

        return sqlExecuteService.ExecuteScalarAsync<string>(sql, parameters);
    }

    public async Task SetCurrentFolderPath(int serverId, string? folderPath)
    {
        const string sql =
            """
            UPDATE servers
            SET current_folder_path = @folderPath
            WHERE id = @id;
            """;

        IEnumerable<KeyValuePair<string, object?>> parameters = new KeyValuePair<string, object?>[]
        {
            SqlDatabaseExtensions.CreateParam("id", serverId),
            SqlDatabaseExtensions.CreateParam("folderPath", folderPath),
        };

        await sqlExecuteService.ExecuteNonQueryAsync(sql, parameters);
    }

    private FileSystemItemSortBy? CreateFileSystemItemSortBy(DbDataReader reader)
    {
        long? sortByType = reader.GetInt64Nullable("sort_by_type");
        long? sortByDirection = reader.GetInt64Nullable("sort_by_direction");

        return sortByType.HasValue && sortByDirection.HasValue
            ? new FileSystemItemSortBy()
            {
                Type = (FileSystemItemSortType)sortByType,
                Direction = (FileSystemItemSortDirection)sortByDirection
            }
            : null;
    }

    public Task<FileSystemItemSortBy?> GetSortingOfFolder(int serverId, string folderPath)
    {
        const string sql =
            """
            SELECT sort_by_type, sort_by_direction
            FROM servers_folders
            WHERE server_id = @serverId
              AND folder_path = @folderPath
            LIMIT 1;
            """;

        IEnumerable<KeyValuePair<string, object?>> parameters = new KeyValuePair<string, object?>[]
        {
            SqlDatabaseExtensions.CreateParam("serverId", serverId),
            SqlDatabaseExtensions.CreateParam("folderPath", folderPath),
        };

        return sqlExecuteService.ExecuteReadFirstAsync(CreateFileSystemItemSortBy, sql, parameters);
    }

    public async Task SetSortingOfFolder(int serverId, string folderPath, FileSystemItemSortBy? sortBy)
    {
        const string sql =
            """
            UPDATE servers_folders
            SET sort_by_type = @sortByType,
                sort_by_direction = @sortByDirection
            WHERE server_id = @id
              AND folder_path = @folderPath;
            """;

        long? sortByType = (long?)sortBy?.Type;
        long? sortByDirection = (long?)sortBy?.Direction;
        IEnumerable<KeyValuePair<string, object?>> parameters = new KeyValuePair<string, object?>[]
        {
            SqlDatabaseExtensions.CreateParam("serverId", serverId),
            SqlDatabaseExtensions.CreateParam("folderPath", folderPath),
            SqlDatabaseExtensions.CreateParam("sortByType", sortByType),
            SqlDatabaseExtensions.CreateParam("sortByDirection", sortByDirection),
        };
        
        await sqlExecuteService.ExecuteNonQueryAsync(sql, parameters);
    }
}