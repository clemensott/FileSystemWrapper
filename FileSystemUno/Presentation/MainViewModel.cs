using FileSystemCommon.Services.Database;
using FileSystemCommon.Services.Database.Models;
using FileSystemCommon.Services.Platform;
using FileSystemUno.Presentation.FileSystem;

namespace FileSystemUno.Presentation;

public partial class MainViewModel : ObservableObject
{
    private readonly IServiceProvider serviceProvider;
    private readonly INavigator navigator;

    private IDatabase Database { get; }

    public string? Title { get; }

    public bool HasServerSelection { get; }

    public bool HasSynchronisation { get; }

    public IList<ServerModel> Servers
    {
        get;
        set
        {
            SetProperty(ref field, value);
            ServersEmptyMessage = value.Count == 0 ? "Noch keine Server vorhanden." : string.Empty;
        }
    }

    public string ServersEmptyMessage
    {
        get;
        set => SetProperty(ref field, value);
    }

    public ServerModel? SelectedServer
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                HasSelectedServer = value != null;
                FileSystemBrowser = value == null ? null : new FileSystemBrowserViewModel(value, serviceProvider);
            }
        }
    }

    public bool HasSelectedServer
    {
        get;
        set => SetProperty(ref field, value);
    }

    public FileSystemBrowserViewModel? FileSystemBrowser
    {
        get;
        set => SetProperty(ref field, value);
    }

    public MainViewModel(IPlatform platform, IDatabase database, INavigator navigator, IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
        this.navigator = navigator;

        Database = database;
        Title = "FileSystem Uno";
        HasServerSelection = platform.IsMultiServer;
        HasSynchronisation = platform.HasLocalFileSystem;
        Servers = [];

        // FileSystemBrowser = new FileSystemBrowserViewModel();
    }

    private async Task LoadServers()
    {
        Servers = await Database.Servers.GetServers();
        int? selectedServerId = await Database.Servers.GetSelectedServerId();
        SelectedServer = Servers.FirstOrDefault(server => server.Id == selectedServerId);
        if (SelectedServer == null && HasServerSelection)
        {
            await navigator.NavigateRouteAsync(this, "Servers");
        }
    }

    public async Task Initialize()
    {
        try
        {
            await Database.Servers.Initialize();
            await Database.SyncPairs.Initialize();
            await LoadServers();
        }
        catch (Exception ex)
        {
            await navigator.ShowMessageDialogAsync(this, title: "An error occurred", content: ex.Message);
        }
    }

    [RelayCommand]
    private async Task AddServerAsync()
    {
        ServerModel? newServer =
            await navigator.GetDataAsync<ServerEditViewModel, ServerModel>(this, data: null);
        if (newServer == null) return;

        await Database.Servers.AddServer(newServer);
        await LoadServers();
    }

    [RelayCommand]
    private async Task EditServerAsync(ServerModel originalServer)
    {
        ServerModel? changedServer =
            await navigator.GetDataAsync<ServerEditViewModel, ServerModel>(this, data: originalServer);
        if (changedServer == null) return;

        await Database.Servers.SetServer(changedServer);
        await LoadServers();
    }

    [RelayCommand]
    private async Task DeleteServerAsync(ServerModel server)
    {
        const string deleteLabel = "Delete";
        const string cancelLabel = "Cancel";

        string? result = await navigator.ShowMessageDialogAsync<string>(
            this,
            title: "Delete server?",
            content: $"Do you really want to delete the server „{server.Name}“?",
            buttons:
            [
                new DialogAction(Label: deleteLabel),
                new DialogAction(Label: cancelLabel)
            ]);

        if (result != deleteLabel) return;

        await Database.Servers.RemoveServer(server.Id);
        await LoadServers();
    }

    public async Task SetSelectedServer(ServerModel server)
    {
        await Database.Servers.SetSelectedServerId(server.Id);
        await LoadServers();
        if (SelectedServer != null)
        {
            await navigator.NavigateRouteAsync(this, "FileSystem");
        }
    }
}