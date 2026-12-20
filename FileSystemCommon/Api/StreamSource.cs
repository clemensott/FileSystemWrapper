using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api
{
    // Bewusst nur netstandard2.0-Features (C# 7.3): keine Default-Interface-Members,
    // kein IAsyncEnumerable, keine Nullable-Annotations. Läuft damit auf UWP (.NET Native),
    // Uno (Android, Desktop, WebAssembly) und dotnet core Konsole.
    //
    // Warum Provider statt direkt "Stream"?
    // - UWP:     StorageFile.OpenStreamForReadAsync() ist async -> Stream existiert nicht "einfach so".
    // - Android: Content-URIs / SAF liefern Streams erst beim Öffnen.
    // - WASM:    kein klassisches Dateisystem, Quelle/Ziel ist oft MemoryStream oder JS-Interop.
    // - Konsole: FileStream.
    // Außerdem kann die API-Implementierung das Ziel erst öffnen, wenn die Response erfolgreich
    // (2xx) angekommen ist. So entstehen bei 403/404 keine leeren Dateien.

    /// <summary>
    /// Fertige <see cref="IStreamSource"/>-Implementierungen. Für UWP/Android/Uno-Eigenheiten
    /// einfach <see cref="FromFunc"/> nutzen, z.B. für UWP:
    /// <c>StreamSource.FromFunc(async ct => await storageFile.OpenStreamForReadAsync())</c>.
    /// </summary>
    public static class StreamSource
    {
        public static IStreamSource FromFunc(Func<CancellationToken, Task<Stream>> open)
        {
            if (open == null) throw new ArgumentNullException(nameof(open));
            return new FuncStreamSource(open);
        }

        /// <summary>Öffnet die Datei bei jedem Aufruf neu (nur wo klassische Dateipfade gelten).</summary>
        public static IStreamSource FromFile(string path)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            return new FuncStreamSource(ct => Task.FromResult<Stream>(
                new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true)));
        }

        /// <summary>
        /// Übergibt einen bereits offenen Stream. Der Besitz geht an die API-Implementierung über,
        /// sie disposed ihn. Seekbare Streams werden auf Position 0 zurückgesetzt.
        /// </summary>
        public static IStreamSource FromStream(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            return new FuncStreamSource(ct =>
            {
                if (stream.CanSeek) stream.Position = 0;
                return Task.FromResult(stream);
            });
        }

        public static IStreamSource FromBytes(byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            return new FuncStreamSource(ct => Task.FromResult<Stream>(new MemoryStream(data, false)));
        }

        private sealed class FuncStreamSource : IStreamSource
        {
            private readonly Func<CancellationToken, Task<Stream>> open;

            public FuncStreamSource(Func<CancellationToken, Task<Stream>> open)
            {
                this.open = open;
            }

            public Task<Stream> OpenReadAsync(CancellationToken ct = default) => open(ct);
        }
    }
}