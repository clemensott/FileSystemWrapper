using System;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Content;

namespace FileSystemCommon.Services.Database;

public interface IFileSystemRepo
{    
    Task Initialize();
    
    Task<string?> GetCurrentFolderPath(int serverId);
    
    Task SetCurrentFolderPath(int serverId, string? folderPath);

    Task<FileSystemItemSortBy?> GetSortingOfFolder(int serverId, string folderPath);
    
    Task SetSortingOfFolder(int serverId, string folderPath, FileSystemItemSortBy? sortingOfFolder);
}