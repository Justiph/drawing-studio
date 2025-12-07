using DrawingStudio.Data;
using DrawingStudio.Services;
using DrawingStudio.Services.Navigation;
using DrawingStudio.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using System;
using System.IO;
using Windows.Storage;

namespace DrawingStudio
{
    public partial class App : Application
    {
        public IHost AppHost { get; private set; }
        private Window? _window;
        public Window? MainWindow => _window;

        public App()
        {
            InitializeComponent();

            AppHost = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // DbContextFactory Sqlite
                    services.AddDbContextFactory<AppDbContext>(options =>
                    {
                        var folder = ApplicationData.Current.LocalFolder.Path;
                        var dbPath = Path.Combine(folder, "drawingstudio.db");
                        options.UseSqlite($"Data Source={dbPath}");
                    });

                    // Services
                    services.AddSingleton<INavigationService, NavigationService>();
                    services.AddScoped<IProfileService, ProfileService>();
                    services.AddScoped<IBoardService, BoardService>();
                    services.AddScoped<ITemplateService, TemplateService>();
                    services.AddSingleton<IAppState, AppState>();
                    services.AddSingleton<IThemeService, ThemeService>();

                    // ViewModels
                    services.AddSingleton<MainWindowViewModel>();
                    services.AddTransient<HomeViewModel>();
                    services.AddTransient<BoardManagerViewModel>();
                    services.AddTransient<DrawingBoardViewModel>();
                    services.AddTransient<TemplateManagerViewModel>();

                    // MainWindow – resolve from DI
                    services.AddTransient<MainWindow>();
                })
                .Build();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            // MainWindow from DI
            _window = AppHost.Services.GetRequiredService<MainWindow>();
            _window.Activate();

            // Implement migrations 
            using var db = AppHost.Services
                .GetRequiredService<IDbContextFactory<AppDbContext>>()
                .CreateDbContext();
            db.Database.Migrate();
        }

        public static T GetService<T>()
            where T : class
        {
            if ((Current as App)!.AppHost.Services.GetRequiredService(typeof(T)) is not T service)
            {
                throw new ArgumentException($"{typeof(T)} needs to be registered in ConfigureServices within App.xaml.cs.");
            }
            return service;
        }
    }
}
