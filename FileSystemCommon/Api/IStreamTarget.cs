using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api
{
    /// <summary>
    /// Ziel für Downloads. Die API-Implementierung ruft <see cref="OpenWriteAsync"/> erst nach
    /// erfolgreicher Response auf, schreibt den Inhalt und disposed den Stream danach selbst.
    /// Bei einem Abbruch mitten im Transfer bleibt eine Teildatei zurück, das Aufräumen übernimmt
    /// der Aufrufer (Exception wird weitergereicht).
    /// </summary>
    public interface IStreamTarget
    {
        Task<Stream> OpenWriteAsync(CancellationToken ct = default);
    }
}