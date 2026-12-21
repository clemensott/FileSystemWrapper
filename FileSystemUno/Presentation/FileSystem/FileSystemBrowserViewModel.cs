using FileSystemCommon.Api;
using FileSystemCommon.Api.Models.FileSystem;
using FileSystemCommon.Api.Models.FileSystem.Content;
using FileSystemCommon.Services.Api;
using FileSystemCommon.Services.Database;
using FileSystemCommon.Services.Database.Models;

namespace FileSystemUno.Presentation.FileSystem;

public class FileSystemBrowserViewModel : ObservableObject
{
    private readonly ServerModel server;
    private readonly IApi api;
    private readonly IFileSystemRepo fileSystemRepo;

    public string? CurrentFolderPath
    {
        get;
        set => SetProperty(ref field, value);
    }

    public IFileSystemItem[] FileSystemItems
    {
        get => field;
        set => SetProperty(ref field, value);
    }

    public FileSystemBrowserViewModel(ServerModel server, IServiceProvider serviceProvider)
    {
        this.server = server;
        IApiFactory apiFactory = serviceProvider.GetRequiredService<IApiFactory>();
        api = apiFactory.Create(server);
        fileSystemRepo = serviceProvider.GetRequiredService<IFileSystemRepo>();

        Initialize();
    }

    private async void Initialize()
    {
        await api.LoginAsync(true);
        CurrentFolderPath = await fileSystemRepo.GetCurrentFolderPath(server.Id);
        FolderContent content = await api.Folders.GetContentAsync(CurrentFolderPath ?? string.Empty);
        FileSystemItems =
        [
            .. content.Folders,
            .. content.Files,
        ];
    }
}