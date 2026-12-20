namespace FileSystemCommon.Services.Platform;

public interface IPlatform
{
    /// <summary>
    /// Can platform handle difference servers and switch between them.
    /// </summary>
    bool IsMultiServer { get; }
    
    /// <summary>
    /// Can Platform access local file system and is able to sync files with server. Enables sync functionality.
    /// </summary>
    bool HasLocalFileSystem { get; }
}