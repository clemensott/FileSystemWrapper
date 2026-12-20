using System.Collections.Generic;

namespace FileSystemCommon.Services.Database.Models;

public record SyncPairResultModel(int Id, IList<SyncPairResultFile> Files);