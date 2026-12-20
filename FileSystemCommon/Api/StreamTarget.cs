using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api
{
    /// <summary>
    /// Fertige <see cref="IStreamTarget"/>-Implementierungen. Für UWP/Android/Uno-Eigenheiten
    /// einfach <see cref="FromFunc"/> nutzen, z.B. für UWP:
    /// <c>StreamTarget.FromFunc(async ct => await storageFile.OpenStreamForWriteAsync())</c>.
    /// </summary>
    public static class StreamTarget
    {
        public static IStreamTarget FromFunc(Func<CancellationToken, Task<Stream>> open)
        {
            if (open == null) throw new ArgumentNullException(nameof(open));
            return new FuncStreamTarget(open);
        }

        /// <summary>Überschreibt die Datei (nur wo klassische Dateipfade gelten).</summary>
        public static IStreamTarget FromFile(string path)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            return new FuncStreamTarget(ct => Task.FromResult<Stream>(
                new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true)));
        }

        /// <summary>Lädt in den Speicher, z.B. für Thumbnails oder Uno WebAssembly.</summary>
        public static MemoryStreamTarget ToMemory() => new MemoryStreamTarget();

        private sealed class FuncStreamTarget : IStreamTarget
        {
            private readonly Func<CancellationToken, Task<Stream>> open;

            public FuncStreamTarget(Func<CancellationToken, Task<Stream>> open)
            {
                this.open = open;
            }

            public Task<Stream> OpenWriteAsync(CancellationToken ct = default) => open(ct);
        }
    }
}