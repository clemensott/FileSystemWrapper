namespace FileSystemCommon.Services.Platform;

public class WebPlatform: IPlatform
{
    public bool IsMultiServer { get; } = false;
    public bool HasLocalFileSystem { get; } = false;
}