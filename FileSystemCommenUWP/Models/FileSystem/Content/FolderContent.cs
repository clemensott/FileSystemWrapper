using FileSystemCommonUWP.Models.FileSystem.Files;
using FileSystemCommonUWP.Models.FileSystem.Folders;

namespace FileSystemCommonUWP.Models.FileSystem.Content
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