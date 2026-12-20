using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api
{
    /// <summary>Sammelt den Download im Speicher. <see cref="ToArray"/> geht auch nach dem Dispose.</summary>
    public sealed class MemoryStreamTarget : IStreamTarget
    {
        private MemoryStream stream;

        public Task<Stream> OpenWriteAsync(CancellationToken ct = default)
        {
            stream = new MemoryStream();
            return Task.FromResult<Stream>(stream);
        }

        public byte[] ToArray()
        {
            if (stream == null) throw new InvalidOperationException("Nothing was downloaded yet.");
            return stream.ToArray();
        }

        /// <summary>Neuer, unabhängiger Lese-Stream über das Ergebnis (z.B. für Bild-Controls).</summary>
        public Stream ToReadStream() => new MemoryStream(ToArray(), false);
    }
}