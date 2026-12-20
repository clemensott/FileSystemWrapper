using System;

namespace FileSystemCommon.Api.Models.FileSystem
{
    public interface IPathItem
    {
        string Name { get; }

        string Path { get; }

        Guid? SharedId { get; set; }
    }
}
