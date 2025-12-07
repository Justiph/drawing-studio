using DrawingStudio.Services.Navigation;
using DrawingStudio.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace DrawingStudio;

public sealed partial class MainWindow : Window
{
    private readonly INavigationService _navigationService;

    public MainWindow()
    {
        this.InitializeComponent();

        // Resolve NavigationService from DI
        _navigationService = App.GetService<INavigationService>();
        _navigationService.Initialize(ContentFrame);

        // Fluent: custom titlebar + Mica
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        if (MicaController.IsSupported())
        {
            SystemBackdrop = new MicaBackdrop();
        }

        // Default navigation from Home
        _navigationService.Navigate(typeof(HomePage));
        RootNavView.SelectedItem = RootNavView.MenuItems[0];
    }

    private void RootNavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem item)
        {
            switch (item.Tag)
            {
                case "home":
                    _navigationService.Navigate(typeof(HomePage));
                    break;
                case "boards":
                    _navigationService.Navigate(typeof(BoardManagerPage));
                    break;
                case "templates":
                    _navigationService.Navigate(typeof(TemplateManagerPage));
                    break;
            }
        }
    }

    private void RootNavView_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
    {
        _navigationService.GoBack();
    }
}
