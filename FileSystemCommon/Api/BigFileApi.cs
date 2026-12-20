using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api;

internal sealed class BigFileApi(ApiHttp http) : IBigFileApi
{
    public async Task<Guid> StartAsync(string path, CancellationToken ct)
    {
        // Der Server liefert die UUID als reinen Text (text/plain).
        string text = await http.SendStringAsync(HttpMethod.Post,
            ApiHttp.Url("api/bigFile/start", "path", PathUtils.EncodePath(path)), ct).ConfigureAwait(false);

        return Guid.TryParse(text.Trim().Trim('"'), out Guid uuid)
            ? uuid
            : throw new ApiException(HttpStatusCode.OK, "Start big file upload returned no uuid.", text);
    }

    public Task AppendAsync(Guid uuid, Stream partialFile, CancellationToken ct)
    {
        return http.UploadMultipartAsync(HttpMethod.Post, $"api/bigFile/{ApiHttp.Id(uuid)}/append",
            "PartialFile", "file.part", partialFile, null, ct);
    }

    public Task FinishAsync(Guid uuid, CancellationToken ct)
    {
        return http.SendAsync(HttpMethod.Put, $"api/bigFile/{ApiHttp.Id(uuid)}/finish", ct);
    }

    public Task CancelAsync(Guid uuid, CancellationToken ct)
    {
        return http.SendAsync(HttpMethod.Delete, $"api/bigFile/{ApiHttp.Id(uuid)}", ct);
    }
}