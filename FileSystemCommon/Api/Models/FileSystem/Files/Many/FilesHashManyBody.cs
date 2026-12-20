namespace FileSystemCommon.Api.Models.FileSystem.Files.Many
{
    public class FilesHashManyBody
    {
        public string[] Paths { get; set; }

        public int? PartialSize { get; set; }
    }
}
