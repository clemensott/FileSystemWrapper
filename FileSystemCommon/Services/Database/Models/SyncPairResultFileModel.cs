namespace FileSystemCommon.Services.Database.Models;

public record SyncPairResultFile(string RelativePath, object LocalCompareValue, object ServerCompareValue);