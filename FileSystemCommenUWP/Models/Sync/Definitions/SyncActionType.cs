namespace FileSystemCommonUWP.Models.Sync.Definitions
{
    public enum SyncActionType
    {
        CopyToLocal,
        CopyToServer,
        CopyToLocalByConflict,
        CopyToServerByConflict,
        DeleteFromLocal,
        DeleteFromServer,
        Equal,
        Ignore,
    }
}
