using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using Windows.ApplicationModel;
using Windows.Foundation;
using Windows.Foundation.Collections;
using DrawingStudio.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using DrawingStudio.Services;
using DrawingStudio.Services.Navigation;
using DrawingStudio.ViewModels;


namespace DrawingStudio;

public partial class App : Application
{
    public static IHost AppHost { get; private set; }

    private Window? _window;

    public App()
    {
        this.InitializeComponent();

        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // DbContext Sqlite
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseSqlite("Data Source=drawingstudio.db");
                });

                // Services
                services.AddSingleton<INavigationService, NavigationService>();
                services.AddScoped<IProfileService, ProfileService>();
                services.AddScoped<IBoardService, BoardService>();
                services.AddScoped<ITemplateService, TemplateService>();

                // ViewModels
                services.AddSingleton<MainWindowViewModel>();
                services.AddTransient<HomeViewModel>();

            })
            .Build();
    }

    protected override async void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        base.OnLaunched(args);

        // Tạo scope để lấy DbContext từ DI
        using (var scope = AppHost.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            //await db.Database.EnsureDeletedAsync();
            await db.Database.EnsureCreatedAsync();
        }

        _window = new MainWindow();

        var vm = AppHost.Services.GetRequiredService<MainWindowViewModel>();

        if (_window.Content is FrameworkElement rootElement)
        {
            rootElement.DataContext = vm;
        }

        _window.Activate();
    }
}
