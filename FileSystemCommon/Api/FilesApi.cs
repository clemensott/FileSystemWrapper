using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Files;
using FileSystemCommon.Api.Models.FileSystem.Files.Many;

namespace FileSystemCommon.Api;

internal sealed class FilesApi(ApiHttp http) : IFilesApi
{
    public Task GetAsync(string path, IStreamTarget target, IProgress<long> progress, CancellationToken ct)
    {
        return http.DownloadAsync(ApiHttp.Url("api/files", "path", PathUtils.EncodePath(path)), target, progress,
            ct);
    }

    public Task DownloadAsync(string path, IStreamTarget target, IProgress<long> progress,
        CancellationToken ct)
    {
        return http.DownloadAsync(ApiHttp.Url("api/files/download", "path", PathUtils.EncodePath(path)),
            target, progress, ct);
    }

    public Task GetThumbnailAsync(string path, IStreamTarget target, int width, CancellationToken ct)
    {
        string url = ApiHttp.Url("api/files/thumbnail",
            "path", PathUtils.EncodePath(path),
            "width", ApiHttp.Number(width));
        return http.DownloadAsync(url, target, null, ct);
    }

    public Task<bool> ExistsAsync(string path, CancellationToken ct)
    {
        return http.SendJsonAsync<bool>(HttpMethod.Get,
            ApiHttp.Url("api/files/exists", "path", PathUtils.EncodePath(path)), ct);
    }

    public Task ExistsManyAsync(FilesExistsManyBody body, Func<FileExistsManyItem, Task> onItemFunc,
        CancellationToken ct)
    {
        return http.SendManyAsync(HttpMethod.Post, "api/files/existsMany", ApiHttp.Json(body), onItemFunc, ct);
    }

    public Task<FileItemInfo> GetInfoAsync(string path, bool withThumbnail, CancellationToken ct)
    {
        string url = ApiHttp.Url("api/files/info",
            "path", PathUtils.EncodePath(path),
            "withThumbnail", withThumbnail ? "true" : null);
        return http.SendJsonAsync<FileItemInfo>(HttpMethod.Get, url, ct);
    }

    public Task GetInfoManyAsync(FilesInfoManyBody body, Func<FileInfoManyItem, Task> onItemFunc,
        CancellationToken ct)
    {
        return http.SendManyAsync(HttpMethod.Post, "api/files/infoMany", ApiHttp.Json(body), onItemFunc, ct);
    }

    public Task<string> GetHashAsync(string path, int partialSize, CancellationToken ct)
    {
        string url = ApiHttp.Url("api/files/hash",
            "path", PathUtils.EncodePath(path),
            "partialSize", partialSize > 0 ? ApiHttp.Number(partialSize) : null);
        return http.SendStringAsync(HttpMethod.Get, url, ct);
    }

    public Task GetHashManyAsync(FilesHashManyBody body, Func<FileHashManyItem, Task> onItemFunc,
        CancellationToken ct)
    {
        return http.SendManyAsync(HttpMethod.Post, "api/files/hashMany", ApiHttp.Json(body), onItemFunc, ct);
    }

    public Task CopyAsync(string srcPath, string destPath, CancellationToken ct)
    {
        string url = ApiHttp.Url("api/files/copy",
            "srcPath", PathUtils.EncodePath(srcPath),
            "destPath", PathUtils.EncodePath(destPath));
        return http.SendAsync(HttpMethod.Post, url, ct);
    }

    public Task MoveAsync(string srcPath, string destPath, CancellationToken ct)
    {
        string url = ApiHttp.Url("api/files/move",
            "srcPath", PathUtils.EncodePath(srcPath),
            "destPath", PathUtils.EncodePath(destPath));
        return http.SendAsync(HttpMethod.Post, url, ct);
    }

    public async Task WriteAsync(string path, IStreamSource content, IProgress<long> progress,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(content);

        string url = ApiHttp.Url("api/files", "path", PathUtils.EncodePath(path));
        await using Stream stream = await content.OpenReadAsync(ct).ConfigureAwait(false);
        await http.UploadMultipartAsync(HttpMethod.Post, url, "FileContent", "file", stream, progress, ct)
            .ConfigureAwait(false);
    }

    public Task DeleteAsync(string path, CancellationToken ct)
    {
        return http.SendAsync(HttpMethod.Delete, ApiHttp.Url("api/files", "path", PathUtils.EncodePath(path)), ct);
    }
}