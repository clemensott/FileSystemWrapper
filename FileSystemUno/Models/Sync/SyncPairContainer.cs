using FileSystemCommon.Services.Database.Models;

namespace FileSystemUno.Models.Sync;

public record SyncPairContainer(SyncPairModel Definition, SyncPairRunModel Run);