using FileSystemCommon.Services.Database.Models;

namespace FileSystemUno.Presentation;

public sealed partial class MainPage : Page
{
    private MainViewModel? viewModel;

    public MainPage()
    {
        this.InitializeComponent();
    }

    private async void MainPage_OnDataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
    {
        if (args.NewValue is not MainViewModel model) return;

        viewModel = model;
        await model.Initialize();
    }

    private void OnServerItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is ServerModel server) viewModel?.SetSelectedServer(server);
    }
}