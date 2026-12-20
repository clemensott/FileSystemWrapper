using FileSystemCommon.Api.Models.FileSystem;
using FileSystemCommon.Api.Models.Sync.Definitions;

namespace FileSystemCommon.Services.Database.Models;

public record SyncPairRunModel(
    int Id,
    int ServerId,  
    bool WithSubfolders,
    string Name,
    PathPart[] ServerPath,
    string LocalFolderPath,
    SyncMode Mode,
    SyncCompareType CompareType,
    SyncConflictHandlingType ConflictHandlingType,
    string[] AllowList,
    string[] DenyList);