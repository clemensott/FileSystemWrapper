using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Files;
using FileSystemCommon.Api.Models.FileSystem.Folders;
using FileSystemCommon.Api.Models.Share;

namespace FileSystemCommon.Api
{
    /// <summary>ShareController (jeweils mit eigener Policy, siehe Permissions.Share)</summary>
    public interface IShareApi
    {
        /// <summary>POST api/Share/file</summary>
        Task<FileItem> AddFileAsync(AddFileShareBody body, CancellationToken ct = default);

        /// <summary>GET api/Share/files</summary>
        Task<IReadOnlyList<ShareItem>> GetFilesAsync(CancellationToken ct = default);

        /// <summary>GET api/Share/file/{uuid}</summary>
        Task<ShareItem> GetFileAsync(Guid uuid, CancellationToken ct = default);

        /// <summary>PUT api/Share/file/{uuid}</summary>
        Task<FileItem> EditFileAsync(Guid uuid, EditFileSystemItemShareBody body,
            CancellationToken ct = default);

        /// <summary>DELETE api/Share/file/{uuid}</summary>
        Task DeleteFileAsync(Guid uuid, CancellationToken ct = default);

        /// <summary>POST api/Share/folder</summary>
        Task<FolderItem> AddFolderAsync(AddFolderShareBody body, CancellationToken ct = default);

        /// <summary>GET api/Share/folders</summary>
        Task<IReadOnlyList<ShareItem>> GetFoldersAsync(CancellationToken ct = default);

        /// <summary>GET api/Share/folder/{uuid}</summary>
        Task<ShareItem> GetFolderAsync(Guid uuid, CancellationToken ct = default);

        /// <summary>PUT api/Share/folder/{uuid}</summary>
        Task<FolderItem> EditFolderAsync(Guid uuid, EditFileSystemItemShareBody body,
            CancellationToken ct = default);

        /// <summary>DELETE api/Share/folder/{uuid}</summary>
        Task DeleteFolderAsync(Guid uuid, CancellationToken ct = default);
    }
}