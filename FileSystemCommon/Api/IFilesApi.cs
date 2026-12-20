using System;
using System.Threading;
using System.Threading.Tasks;
using FileSystemCommon.Api.Models.FileSystem.Files;
using FileSystemCommon.Api.Models.FileSystem.Files.Many;

namespace FileSystemCommon.Api
{
     /// <summary>FilesController</summary>
    public interface IFilesApi
    {
        /// <summary>GET api/Files (Content-Disposition: inline). Schreibt den Dateiinhalt ins Ziel.</summary>
        Task GetAsync(string path, IStreamTarget target, IProgress<long>? progress = null,
            CancellationToken ct = default);

        /// <summary>GET api/Files/download. Schreibt den Dateiinhalt ins Ziel.</summary>
        Task DownloadAsync(string path, IStreamTarget target, IProgress<long>? progress = null,
            CancellationToken ct = default);

        /// <summary>
        /// GET api/Files/thumbnail. JPEG-Daten ins Ziel (z.B. <see cref="StreamTarget.ToMemory"/>).
        /// Der Server ignoriert aktuell den Parameter width und liefert immer 1000 px.
        /// </summary>
        Task GetThumbnailAsync(string path, IStreamTarget target, int width = 1000,
            CancellationToken ct = default);

        /// <summary>GET api/Files/exists</summary>
        Task<bool> ExistsAsync(string path, CancellationToken ct = default);

        /// <summary>
        /// POST api/Files/existsMany. Der Server streamt die Items als aneinandergehängte
        /// JSON-Objekte ohne Trennzeichen. <paramref name="onItemFunc"/> wird für jedes Item aufgerufen,
        /// sobald es vollständig angekommen ist (und abgewartet, bevor das nächste kommt).
        /// Als Liste: <see cref="FilesApiExtensions.ExistsManyToListAsync"/>.
        /// </summary>
        Task ExistsManyAsync(FilesExistsManyBody body, Func<FileExistsManyItem, Task> onItemFunc,
            CancellationToken ct = default);

        /// <summary>GET api/Files/info</summary>
        Task<FileItemInfo> GetInfoAsync(string path, bool withThumbnail = false,
            CancellationToken ct = default);

        /// <summary>
        /// POST api/Files/infoMany (Streaming + Callback wie bei existsMany).
        /// Als Liste: <see cref="FilesApiExtensions.GetInfoManyToListAsync"/>.
        /// </summary>
        Task GetInfoManyAsync(FilesInfoManyBody body, Func<FileInfoManyItem, Task> onItemFunc,
            CancellationToken ct = default);

        /// <summary>GET api/Files/hash. SHA1 als Base64; partialSize &gt; 0 hasht nur den Anfang.</summary>
        Task<string> GetHashAsync(string path, int partialSize = 0, CancellationToken ct = default);

        /// <summary>
        /// POST api/Files/hashMany (Streaming + Callback wie bei existsMany).
        /// Als Liste: <see cref="FilesApiExtensions.GetHashManyToListAsync"/>.
        /// </summary>
        Task GetHashManyAsync(FilesHashManyBody body, Func<FileHashManyItem, Task> onItemFunc,
            CancellationToken ct = default);

        /// <summary>POST api/Files/copy</summary>
        Task CopyAsync(string srcPath, string destPath, CancellationToken ct = default);

        /// <summary>POST api/Files/move</summary>
        Task MoveAsync(string srcPath, string destPath, CancellationToken ct = default);

        /// <summary>
        /// POST api/Files (multipart/form-data, Feld "FileContent"). Schreibt die Datei in einem Request.
        /// Für große Dateien oder WebAssembly lieber <see cref="IBigFileApi"/> bzw.
        /// <see cref="BigFileApiExtensions.UploadAsync"/> nutzen.
        /// </summary>
        Task WriteAsync(string path, IStreamSource content, IProgress<long>? progress = null,
            CancellationToken ct = default);

        /// <summary>DELETE api/Files</summary>
        Task DeleteAsync(string path, CancellationToken ct = default);
    }
}