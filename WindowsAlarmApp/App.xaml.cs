using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Threading;

using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

using Prism.Ioc;
using Prism.Mvvm;
using Prism.Unity;
using Unity.Lifetime;

using WindowsAlarmApp.Constants;
using WindowsAlarmApp.Contracts.Services;
using WindowsAlarmApp.Core.Contracts.Services;
using WindowsAlarmApp.Core.Services;
using WindowsAlarmApp.Core.Repositories;
using WindowsAlarmApp.Models;
using WindowsAlarmApp.Services;
using WindowsAlarmApp.ViewModels;
using WindowsAlarmApp.Views;
using WindowsAlarm.Infrastructure.Data;
using WindowsAlarm.Infrastructure.Repositories;

namespace WindowsAlarmApp;

// For more information about application lifecycle events see https://docs.microsoft.com/dotnet/framework/wpf/app-development/application-management-overview
// For docs about using Prism in WPF see https://prismlibrary.com/docs/wpf/introduction.html

// WPF UI elements use language en-US by default.
// If you need to support other cultures make sure you add converters and review dates and numbers in your UI to ensure everything adapts correctly.
// Tracking issue for improving this is https://github.com/dotnet/wpf/issues/1946
public partial class App : PrismApplication
{
    private string[] _startUpArgs;

    public App()
    {
    }

    protected override Window CreateShell()
        => Container.Resolve<ShellWindow>();

    protected override async void OnInitialized()
    {
        // Initialize database
        await InitializeDatabaseAsync();

        var themeSelectorService = Container.Resolve<IThemeSelectorService>();
        themeSelectorService.InitializeTheme();

        var persistAndRestoreService = Container.Resolve<IPersistAndRestoreService>();
        persistAndRestoreService.RestoreData();

        base.OnInitialized();
    }

    private async Task InitializeDatabaseAsync()
    {
        try
        {
            var context = Container.Resolve<AlarmDbContext>();
            await context.Database.EnsureCreatedAsync();
        }
        catch (Exception ex)
        {
            // TODO: Add proper error logging
            MessageBox.Show($"データベースの初期化に失敗しました: {ex.Message}", "エラー", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        _startUpArgs = e.Args;
        base.OnStartup(e);
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        // Configuration
        var configuration = BuildConfiguration();
        var appConfig = configuration
            .GetSection(nameof(AppConfig))
            .Get<AppConfig>();

        // Register configurations to IoC
        containerRegistry.RegisterInstance<IConfiguration>(configuration);
        containerRegistry.RegisterInstance<AppConfig>(appConfig);

        // Database Context
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var dbPath = Path.Combine(appDataPath, "WindowsAlarm", "alarm.db");
        
        System.Diagnostics.Debug.WriteLine($"データベースファイルパス: {dbPath}");
        
        // Ensure directory exists
        var directory = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
            System.Diagnostics.Debug.WriteLine($"データベースディレクトリを作成: {directory}");
        }

        containerRegistry.Register<DbContextOptions<AlarmDbContext>>(() =>
        {
            var optionsBuilder = new DbContextOptionsBuilder<AlarmDbContext>();
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
            optionsBuilder.EnableSensitiveDataLogging();
            optionsBuilder.LogTo(message => System.Diagnostics.Debug.WriteLine($"EF: {message}"));
            return optionsBuilder.Options;
        });

        containerRegistry.RegisterSingleton<AlarmDbContext>();

        // Data Access Layer  
        containerRegistry.Register<IAlarmRepository, AlarmRepository>();
        containerRegistry.Register<IHolidayRepository, HolidayRepository>();
        containerRegistry.Register<IUnitOfWork, UnitOfWork>();

        // Business Services (placeholder - will implement later)
        // containerRegistry.Register<IAlarmService, AlarmService>();
        // containerRegistry.Register<IHolidayService, HolidayService>();
        // containerRegistry.Register<INotificationService, NotificationService>();
        // containerRegistry.Register<IAudioService, AudioService>();

        // Core Services
        containerRegistry.Register<IFileService, FileService>();

        // App Services
        containerRegistry.Register<IThemeSelectorService, ThemeSelectorService>();
        containerRegistry.Register<IPersistAndRestoreService, PersistAndRestoreService>();

        // Views
        containerRegistry.RegisterForNavigation<MainPage, MainViewModel>(PageKeys.Main);
        containerRegistry.RegisterForNavigation<AlarmListView, AlarmListViewModel>("AlarmList");
        containerRegistry.RegisterForNavigation<AlarmEditView, AlarmEditViewModel>("AlarmEdit");
        containerRegistry.RegisterForNavigation<ShellWindow, ShellViewModel>();
    }

    private IConfiguration BuildConfiguration()
    {
        var appLocation = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
        return new ConfigurationBuilder()
            .SetBasePath(appLocation)
            .AddJsonFile("appsettings.json")
            .AddCommandLine(_startUpArgs)
            .Build();
    }

    private void OnExit(object sender, ExitEventArgs e)
    {
        var persistAndRestoreService = Container.Resolve<IPersistAndRestoreService>();
        persistAndRestoreService.PersistData();
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        // TODO: Please log and handle the exception as appropriate to your scenario
        // For more info see https://docs.microsoft.com/dotnet/api/system.windows.application.dispatcherunhandledexception?view=netcore-3.0
    }
}
