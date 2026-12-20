using System;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Content;

namespace FileSystemCommon.Services.Database;

public class FileSystemRepo: IFileSystemRepo
{
    public Task<string?> GetCurrentFolderPath(int serverId)
    {
        throw new NotImplementedException();
    }

    public Task SetCurrentFolderPath(int serverId, string folderPath)
    {
        throw new NotImplementedException();
    }

    public Task<FileSystemItemSortBy> GetSortingOfFolder(int serverId, string folderPath)
    {
        throw new NotImplementedException();
    }

    public Task SetSortingOfFolder(int serverId, string folderPath, FileSystemItemSortBy sortingOfFolder)
    {
        throw new NotImplementedException();
    }
}