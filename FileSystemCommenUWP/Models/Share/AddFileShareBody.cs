using FileSystemCommonUWP.Models.FileSystem.Files;

namespace FileSystemCommonUWP.Models.Share
{
    public class AddFileShareBody : EditFileSystemItemShareBody
    {
        // Virtual Path
        public string Path { get; set; }

        public FileItemPermission Permission { get; set; }
    }
}