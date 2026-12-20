using System;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Content;
using FileSystemCommon.Api.Models.FileSystem.Files.Change;
using FileSystemCommon.Api.Models.FileSystem.Folders;
using FileSystemCommon.Api.Models.FileSystem.Folders.Change;

namespace FileSystemCommon.Api;

internal sealed class FoldersApi(ApiHttp http) : IFoldersApi
{
    public Task<bool> ExistsAsync(string path, CancellationToken ct)
    {
        return http.SendJsonAsync<bool>(HttpMethod.Get,
            ApiHttp.Url("api/folders/exists", "path", PathUtils.EncodePath(path)), ct);
    }

    public Task<FolderContent> GetContentAsync(string path, FileSystemItemSortType sortType,
        FileSystemItemSortDirection sortDirection, CancellationToken ct)
    {
        string url = ApiHttp.Url("api/folders/content",
            "path", PathUtils.EncodePath(path),
            "sortType", sortType.ToString(),
            "sortDirection", sortDirection.ToString());
        return http.SendJsonAsync<FolderContent>(HttpMethod.Get, url, ct);
    }

    public Task<FolderItemInfo> GetInfoAsync(string path, CancellationToken ct)
    {
        return http.SendJsonAsync<FolderItemInfo>(HttpMethod.Get,
            ApiHttp.Url("api/folders/info", "path", PathUtils.EncodePath(path)), ct);
    }

    public Task<FolderItemInfoWithSize> GetInfoWithSizeAsync(string path, CancellationToken ct)
    {
        return http.SendJsonAsync<FolderItemInfoWithSize>(HttpMethod.Get,
            ApiHttp.Url("api/folders/infoWithSize", "path", PathUtils.EncodePath(path)), ct);
    }

    public Task<FolderItemInfo> CreateAsync(string path, CancellationToken ct)
    {
        return http.SendJsonAsync<FolderItemInfo>(HttpMethod.Post,
            ApiHttp.Url("api/folders", "path", PathUtils.EncodePath(path)), ct);
    }

    public Task DownloadZipAsync(string path, IStreamTarget target, IProgress<long> progress,
        CancellationToken ct)
    {
        return http.DownloadAsync(ApiHttp.Url("api/folders/zip", "path", PathUtils.EncodePath(path)),
            target, progress, ct);
    }

    public Task DeleteAsync(string path, bool recursive, CancellationToken ct)
    {
        string url = ApiHttp.Url("api/folders",
            "path", PathUtils.EncodePath(path),
            "recursive", recursive ? "true" : "false");
        return http.SendAsync(HttpMethod.Delete, url, ct);
    }

    public Task<FolderChangeResult> GetFolderChangesAsync(string path, DateTime since, int page, int pageSize,
        CancellationToken ct)
    {
        return http.SendJsonAsync<FolderChangeResult>(HttpMethod.Get,
            ChangesUrl("api/folders/folderChanges", path, since, page, pageSize), ct);
    }

    public Task<FileChangeResult> GetFileChangesAsync(string path, DateTime since, int page, int pageSize,
        CancellationToken ct)
    {
        return http.SendJsonAsync<FileChangeResult>(HttpMethod.Get,
            ChangesUrl("api/folders/fileChanges", path, since, page, pageSize), ct);
    }

    private static string ChangesUrl(string route, string path, DateTime since, int page, int pageSize)
    {
        return ApiHttp.Url(route,
            "path", PathUtils.EncodePath(path),
            "since", since.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            "page", ApiHttp.Number(page),
            "pageSize", ApiHttp.Number(pageSize));
    }
}