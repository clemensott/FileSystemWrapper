using System.Diagnostics.CodeAnalysis;
using FileSystemCommon.Services.Api;
using FileSystemCommon.Services.Config;
using FileSystemCommon.Services.Database;
using FileSystemCommon.Services.Database.Models;
using FileSystemCommon.Services.Platform;

namespace FileSystemUno;

public partial class App : Application
{
    /// <summary>
    /// Initializes the singleton application object. This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        this.InitializeComponent();
    }

    protected Window? MainWindow { get; private set; }
    protected IHost? Host { get; private set; }

    [SuppressMessage("Trimming",
        "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code",
        Justification = "Uno.Extensions APIs are used in a way that is safe for trimming in this template context.")]
    protected async override void OnLaunched(LaunchActivatedEventArgs args)
    {
        var builder = this.CreateBuilder(args)
            // Add navigation support for toolkit controls such as TabBar and NavigationView
            .UseToolkitNavigation()
            .Configure(host => host
#if DEBUG
                // Switch to Development environment when running in DEBUG
                .UseEnvironment(Environments.Development)
#endif
                .UseLogging(configure: (context, logBuilder) =>
                {
                    // Configure log levels for different categories of logging
                    logBuilder
                        .SetMinimumLevel(
                            context.HostingEnvironment.IsDevelopment() ? LogLevel.Information : LogLevel.Warning)

                        // Default filters for core Uno Platform namespaces
                        .CoreLogLevel(LogLevel.Warning);

                    // Uno Platform namespace filter groups
                    // Uncomment individual methods to see more detailed logging
                    //// Generic Xaml events
                    //logBuilder.XamlLogLevel(LogLevel.Debug);
                    //// Layout specific messages
                    //logBuilder.XamlLayoutLogLevel(LogLevel.Debug);
                    //// Storage messages
                    //logBuilder.StorageLogLevel(LogLevel.Debug);
                    //// Binding related messages
                    //logBuilder.XamlBindingLogLevel(LogLevel.Debug);
                    //// Binder memory references tracking
                    //logBuilder.BinderMemoryReferenceLogLevel(LogLevel.Debug);
                    //// DevServer and HotReload related
                    //logBuilder.HotReloadCoreLogLevel(LogLevel.Information);
                    //// Debug JS interop
                    //logBuilder.WebAssemblyLogLevel(LogLevel.Debug);
                }, enableUnoLogging: true)
                .UseConfiguration(configure: configBuilder =>
                    configBuilder
                        .EmbeddedSource<App>()
                        .Section<AppConfig>()
                )
                .UseHttp((context, services) =>
                {
#if DEBUG
                    // DelegatingHandler will be automatically injected
                    services.AddTransient<DelegatingHandler, DebugHttpHandler>();
#endif
                })
                .ConfigureServices((context, services) =>
                {
                    // TODO: Register your services
                    services
                        .AddSingleton<IConfigProvider, ConfigProvider>()
                        .AddSingleton<IApiFactory, ApiFactory>();

#if __ANDROID__ || __DESKTOP__
                    services
                        .AddSingleton<IPlatform, FullPlatform>()
                        .AddSingleton<ISqlExecuteService, SqliteExecuteService>()
                        .AddSingleton<IDatabase, SqlDatabase>()
                        .AddSingleton<IServersRepo, ServersRepo>()
                        .AddSingleton<IFileSystemRepo, FileSystemRepo>()
                        .AddSingleton<ISyncPairsRepo, SyncPairsRepo>();
#else
                    services
                        .AddSingleton<IPlatform, WebPlatform>()
                        .AddSingleton<IDatabase, WebDatabase>();
#endif
                })
                .UseNavigation(RegisterRoutes)
            );
        MainWindow = builder.Window;

#if DEBUG
        MainWindow.UseStudio();
#endif
        MainWindow.Title = "File System Wrapper";
        MainWindow.SetWindowIcon();

        Host = await MainWindow.InitializeNavigationAsync(
            () => Task.FromResult(builder.Build()),
            initialRoute: "Main"
        );
    }

    private static void RegisterRoutes(IViewRegistry views, IRouteRegistry routes)
    {
        views.Register(
            new ViewMap<MainPage, MainViewModel>(),
            // DataViewMap: ServerEditData wird dem ServerEditViewModel-Konstruktor übergeben
            new DataViewMap<ServerEditPage, ServerEditViewModel, ServerModel>()
        );

        routes.Register(
            new RouteMap("Main", View: views.FindByViewModel<MainViewModel>(), IsDefault: true)
        );
        // routes.Register(
        //     new RouteMap("Main", View: views.FindByViewModel<MainViewModel>(), IsDefault: true,
        //         Nested:
        //         [
        //             new RouteMap("ServerEdit", View: views.FindByViewModel<ServerEditViewModel>())
        //         ])
        // );
    }
}