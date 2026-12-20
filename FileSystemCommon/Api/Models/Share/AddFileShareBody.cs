using FileSystemCommon.Api.Models.FileSystem.Files;

namespace FileSystemCommon.Api.Models.Share
{
    public class AddFileShareBody : EditFileSystemItemShareBody
    {
        // Virtual Path
        public string Path { get; set; }

        public FileItemPermission Permission { get; set; }
    }
}