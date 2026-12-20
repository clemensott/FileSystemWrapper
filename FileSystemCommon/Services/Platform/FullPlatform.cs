namespace FileSystemCommon.Services.Platform;

public class FullPlatform: IPlatform
{
    public bool IsMultiServer { get; } = true;
    public bool HasLocalFileSystem { get; }  = true;
}