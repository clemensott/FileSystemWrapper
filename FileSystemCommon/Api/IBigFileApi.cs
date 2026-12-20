using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api
{
    public interface IBigFileApi
    {
        /// <summary>POST api/BigFile/start. Liefert die Upload-UUID.</summary>
        Task<Guid> StartAsync(string path, CancellationToken ct = default);

        /// <summary>
        /// POST api/BigFile/{uuid}/append (multipart/form-data, Feld "PartialFile").
        /// Hängt den Stream an die temporäre Datei an. Chunks müssen nacheinander gesendet werden.
        /// Die Implementierung disposed den übergebenen Stream.
        /// </summary>
        Task AppendAsync(Guid uuid, Stream partialFile, CancellationToken ct = default);

        /// <summary>PUT api/BigFile/{uuid}/finish. Verschiebt die temporäre Datei an den Zielpfad.</summary>
        Task FinishAsync(Guid uuid, CancellationToken ct = default);

        /// <summary>DELETE api/BigFile/{uuid}. Bricht den Upload ab und löscht die temporäre Datei.</summary>
        Task CancelAsync(Guid uuid, CancellationToken ct = default);
    }
}