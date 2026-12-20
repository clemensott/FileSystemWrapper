using System;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Content;
using FileSystemCommon.Api.Models.FileSystem.Files.Change;
using FileSystemCommon.Api.Models.FileSystem.Folders;
using FileSystemCommon.Api.Models.FileSystem.Folders.Change;

namespace FileSystemCommon.Api
{
    /// <summary>FoldersController</summary>
    public interface IFoldersApi
    {
        /// <summary>GET api/Folders/exists</summary>
        Task<bool> ExistsAsync(string path, CancellationToken ct = default);

        /// <summary>GET api/Folders/content. Leerer Pfad = Wurzel (alle Shares).</summary>
        Task<FolderContent> GetContentAsync(string path = "",
            FileSystemItemSortType sortType = FileSystemItemSortType.Name,
            FileSystemItemSortDirection sortDirection = FileSystemItemSortDirection.ASC,
            CancellationToken ct = default);

        /// <summary>GET api/Folders/info</summary>
        Task<FolderItemInfo> GetInfoAsync(string path, CancellationToken ct = default);

        /// <summary>GET api/Folders/infoWithSize</summary>
        Task<FolderItemInfoWithSize> GetInfoWithSizeAsync(string path, CancellationToken ct = default);

        /// <summary>POST api/Folders</summary>
        Task<FolderItemInfo> CreateAsync(string path, CancellationToken ct = default);

        /// <summary>GET api/Folders/zip. Schreibt das ZIP-Archiv des Ordners ins Ziel.</summary>
        Task DownloadZipAsync(string path, IStreamTarget target, IProgress<long> progress = null,
            CancellationToken ct = default);

        /// <summary>DELETE api/Folders</summary>
        Task DeleteAsync(string path, bool recursive = false, CancellationToken ct = default);

        /// <summary>GET api/Folders/folderChanges</summary>
        Task<FolderChangeResult> GetFolderChangesAsync(string path, DateTime since, int page = 0,
            int pageSize = 1000, CancellationToken ct = default);

        /// <summary>GET api/Folders/fileChanges</summary>
        Task<FileChangeResult> GetFileChangesAsync(string path, DateTime since, int page = 0,
            int pageSize = 1000, CancellationToken ct = default);
    }
}