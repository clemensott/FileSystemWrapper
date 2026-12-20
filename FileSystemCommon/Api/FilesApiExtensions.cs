using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Files.Many;

namespace FileSystemCommon.Api
{
    /// <summary>Sammelt die Callback-Ergebnisse der *Many-Endpunkte in einer Liste.</summary>
    public static class FilesApiExtensions
    {
        public static async Task<List<FileExistsManyItem>> ExistsManyToListAsync(this IFilesApi api,
            FilesExistsManyBody body, CancellationToken ct = default)
        {
            List<FileExistsManyItem> items = new List<FileExistsManyItem>();
            await api.ExistsManyAsync(body, item =>
            {
                items.Add(item);
                return Task.CompletedTask;
            }, ct).ConfigureAwait(false);
            return items;
        }

        public static async Task<List<FileInfoManyItem>> GetInfoManyToListAsync(this IFilesApi api,
            FilesInfoManyBody body, CancellationToken ct = default)
        {
            List<FileInfoManyItem> items = new List<FileInfoManyItem>();
            await api.GetInfoManyAsync(body, item =>
            {
                items.Add(item);
                return Task.CompletedTask;
            }, ct).ConfigureAwait(false);
            return items;
        }

        public static async Task<List<FileHashManyItem>> GetHashManyToListAsync(this IFilesApi api,
            FilesHashManyBody body, CancellationToken ct = default)
        {
            List<FileHashManyItem> items = new List<FileHashManyItem>();
            await api.GetHashManyAsync(body, item =>
            {
                items.Add(item);
                return Task.CompletedTask;
            }, ct).ConfigureAwait(false);
            return items;
        }
    }
}