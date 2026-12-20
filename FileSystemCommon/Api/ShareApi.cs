using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Files;
using FileSystemCommon.Api.Models.FileSystem.Folders;
using FileSystemCommon.Api.Models.Share;

namespace FileSystemCommon.Api;

internal sealed class ShareApi(ApiHttp http) : IShareApi
{
    public Task<FileItem> AddFileAsync(AddFileShareBody body, CancellationToken ct)
    {
        return http.SendJsonAsync<FileItem>(HttpMethod.Post, "api/share/file", ct, ApiHttp.Json(body));
    }

    public async Task<IReadOnlyList<ShareItem>> GetFilesAsync(CancellationToken ct)
    {
        return await http.SendJsonAsync<ShareItem[]>(HttpMethod.Get, "api/share/files", ct)
            .ConfigureAwait(false);
    }

    public Task<ShareItem> GetFileAsync(Guid uuid, CancellationToken ct)
    {
        return http.SendJsonAsync<ShareItem>(HttpMethod.Get, $"api/share/file/{ApiHttp.Id(uuid)}", ct);
    }

    public Task<FileItem> EditFileAsync(Guid uuid, EditFileSystemItemShareBody body, CancellationToken ct)
    {
        return http.SendJsonAsync<FileItem>(HttpMethod.Put, $"api/share/file/{ApiHttp.Id(uuid)}", ct,
            ApiHttp.Json(body));
    }

    public Task DeleteFileAsync(Guid uuid, CancellationToken ct)
    {
        return http.SendAsync(HttpMethod.Delete, $"api/share/file/{ApiHttp.Id(uuid)}", ct);
    }

    public Task<FolderItem> AddFolderAsync(AddFolderShareBody body, CancellationToken ct)
    {
        return http.SendJsonAsync<FolderItem>(HttpMethod.Post, "api/share/folder", ct, ApiHttp.Json(body));
    }

    public async Task<IReadOnlyList<ShareItem>> GetFoldersAsync(CancellationToken ct)
    {
        return await http.SendJsonAsync<ShareItem[]>(HttpMethod.Get, "api/share/folders", ct)
            .ConfigureAwait(false);
    }

    public Task<ShareItem> GetFolderAsync(Guid uuid, CancellationToken ct)
    {
        return http.SendJsonAsync<ShareItem>(HttpMethod.Get, $"api/share/folder/{ApiHttp.Id(uuid)}", ct);
    }

    public Task<FolderItem> EditFolderAsync(Guid uuid, EditFileSystemItemShareBody body, CancellationToken ct)
    {
        return http.SendJsonAsync<FolderItem>(HttpMethod.Put, $"api/share/folder/{ApiHttp.Id(uuid)}", ct,
            ApiHttp.Json(body));
    }

    public Task DeleteFolderAsync(Guid uuid, CancellationToken ct)
    {
        return http.SendAsync(HttpMethod.Delete, $"api/share/folder/{ApiHttp.Id(uuid)}", ct);
    }
}