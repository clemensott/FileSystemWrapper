using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api
{
    /// <summary>
    /// Quelle für Uploads. Die API-Implementierung ruft <see cref="OpenReadAsync"/> auf, liest den
    /// Stream und disposed ihn danach selbst.
    /// </summary>
    public interface IStreamSource
    {
        Task<Stream> OpenReadAsync(CancellationToken ct = default);
    }
}