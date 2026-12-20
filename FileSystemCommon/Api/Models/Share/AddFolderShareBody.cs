using FileSystemCommon.Api.Models.FileSystem.Folders;

namespace FileSystemCommon.Api.Models.Share
{
    public class AddFolderShareBody : EditFileSystemItemShareBody
    {
        // Virtual Path
        public string Path { get; set; }

        public FolderItemPermission Permission { get; set; }
    }
}