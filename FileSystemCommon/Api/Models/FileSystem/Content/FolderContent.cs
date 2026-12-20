using FileSystemCommon.Api.Models.FileSystem.Files;
using FileSystemCommon.Api.Models.FileSystem.Folders;

namespace FileSystemCommon.Api.Models.FileSystem.Content
{
    public class FolderContent : IFileSystemSortItem
    {
        public PathPart[] Path { get; set; } = new PathPart[0];

        public FolderItemPermission Permission { get; set; }

        public string[] SortKeys { get; set; }

        public FolderSortItem[] Folders { get; set; } = new FolderSortItem[0];

        public FileSortItem[] Files { get; set; } = new FileSortItem[0];
    }
}