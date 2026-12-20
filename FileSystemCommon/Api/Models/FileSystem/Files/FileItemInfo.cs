using System;
using System.IO;

namespace FileSystemCommon.Api.Models.FileSystem.Files
{
    public struct FileItemInfo : IFileItem
    {
        public string Name { get; set; }

        public string Extension { get; set; }

        public string Path { get; set; }

        public Guid? SharedId { get; set; }

        public FileItemPermission Permission { get; set; }

        IFileSystemItemPermission IFileSystemItem.Permission
        {
            get => Permission;
            set => Permission = (FileItemPermission)value;
        }

        public long Size { get; set; }

        public DateTime LastWriteTime { get; set; }

        public DateTime LastAccessTime { get; set; }

        public DateTime CreationTime { get; set; }

        public FileAttributes Attributes { get; set; }

        /// <summary>
        /// Contains a thumbnail encoded in Base 64 if file is an image and parameter "withThumbnail" is set.
        /// Is null otherwise.
        /// </summary>
        public string ThumbnailBase64 { get; set; }
    }
}
