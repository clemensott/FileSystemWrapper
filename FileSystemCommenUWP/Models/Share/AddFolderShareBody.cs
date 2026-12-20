using FileSystemCommonUWP.Models.FileSystem.Folders;

namespace FileSystemCommonUWP.Models.Share
{
    public class AddFolderShareBody : EditFileSystemItemShareBody
    {
        // Virtual Path
        public string Path { get; set; }

        public FolderItemPermission Permission { get; set; }
    }
}