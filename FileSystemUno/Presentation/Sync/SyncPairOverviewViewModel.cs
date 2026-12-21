using FileSystemCommon.Api;
using FileSystemCommon.Services.Api;
using FileSystemCommon.Services.Database;
using FileSystemCommon.Services.Database.Models;

namespace FileSystemUno.Presentation.Sync;

public class SyncPairOverviewViewModel : ObservableObject
{
    private readonly ServerModel server;
    private readonly IApi api;
    private readonly ISyncPairsRepo syncPairsRepo;

    public SyncPairModel[] SyncPairs
    {
        get;
        set => SetProperty(ref field, value);
    }

    public SyncPairOverviewViewModel(ServerModel server, IServiceProvider serviceProvider)
    {
        this.server = server;
        IApiFactory apiFactory = serviceProvider.GetRequiredService<IApiFactory>();
        api = apiFactory.Create(server);
        syncPairsRepo = serviceProvider.GetRequiredService<ISyncPairsRepo>();

        Initialize();
    }

    private async void Initialize()
    {
        await api.LoginAsync(true);
        SyncPairs = (await syncPairsRepo.GetSyncPairs()).ToArray();
    }
}