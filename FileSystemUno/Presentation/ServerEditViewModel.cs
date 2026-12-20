using FileSystemCommon.Api;
using FileSystemCommon.Services.Api;
using FileSystemCommon.Services.Database.Models;

namespace FileSystemUno.Presentation;

public partial class ServerEditViewModel : ObservableObject
{
    private readonly ServerModel? originalModel;
    private readonly INavigator navigator;
    private readonly IApiFactory apiFactory;

    public string Title { get; }

    public string Name
    {
        get;
        set
        {
            if (SetProperty(ref field, value)) SaveCommand.NotifyCanExecuteChanged();
        }
    }

    public string BaseUrl
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                SaveCommand.NotifyCanExecuteChanged();
                CheckBaseUrl(value);   
            }
        }
    }

    public string BaseUrlCheckMessage
    {
        get;
        set => SetProperty(ref field, value);
    }

    public string Username
    {
        get;
        set => SetProperty(ref field, value);
    }

    public string Password
    {
        get;
        set => SetProperty(ref field, value);
    }

    public string ErrorMessage
    {
        get;
        set => SetProperty(ref field, value);
    }

    public ServerEditViewModel(ServerModel? originalModel, INavigator navigator, IApiFactory apiFactory)
    {
        this.originalModel = originalModel;
        this.apiFactory = apiFactory;
        this.navigator = navigator;

        Title = originalModel == null ? "New Server" : "Edit Server";
        Name = originalModel?.Name ?? string.Empty;
        BaseUrl = originalModel?.BaseUrl ?? string.Empty;
        BaseUrlCheckMessage = string.Empty;
        Username = originalModel?.Username ?? string.Empty;
        Password = string.Empty;
        ErrorMessage = string.Empty;
    }

    private static bool IsValidUrl(string url)
        => Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
           && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    private async void CheckBaseUrl(string baseUrl)
    {
        if (!IsValidUrl(baseUrl))
        {
            BaseUrlCheckMessage = "Invalid format";
            return;
        }

        BaseUrlCheckMessage = "Try to reach server...";

        ServerModel serverModel = new ServerModel(0, Name, BaseUrl, Username, Password);
        IApi api = apiFactory.Create(serverModel);
        BaseUrlCheckMessage = await api.TryPingAsync() ? string.Empty : "Server could not be reached";
    }

    private bool CanSave() => !string.IsNullOrWhiteSpace(Name) && IsValidUrl(BaseUrl);

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        try
        {
            ServerModel serverModel = new ServerModel(originalModel?.Id ?? 0, Name, BaseUrl, Username, Password);
            IApi api = apiFactory.Create(serverModel);
            await api.LoginAsync(false);
            await navigator.NavigateBackWithResultAsync(this, data: serverModel);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await navigator.NavigateBackWithResultAsync(this, data: null);
    }
}