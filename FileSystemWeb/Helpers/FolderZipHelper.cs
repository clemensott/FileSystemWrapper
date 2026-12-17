using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemWeb.Helpers;

static class FolderZipHelper
{
    private static IEnumerable<string> GetFiles(string folder)
    {
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,                 // Ordner ohne Berechtigung überspringen statt Exception
            AttributesToSkip = FileAttributes.ReparsePoint // Symlinks/Junctions überspringen (verhindert Endlosschleifen)
        };

        return Directory.EnumerateFiles(folder, "*", options);
    }

    public static async Task Zip(string path, Stream output, CancellationToken ct)
    {
        using ZipArchive zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true);

        foreach (var filePath in GetFiles(path))
        {
            ct.ThrowIfCancellationRequested();

            var entryName = Path.GetRelativePath(path, filePath).Replace('\\', '/');
            var entry = zip.CreateEntry(entryName, CompressionLevel.Fastest);

            await using var entryStream = entry.Open();
            await using var file = File.OpenRead(filePath);
            await file.CopyToAsync(entryStream, ct);
        }
    } 
}