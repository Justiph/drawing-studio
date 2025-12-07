using DrawingStudio.Data.Models;
using Microsoft.UI.Xaml;

namespace DrawingStudio.Services
{
    public class ThemeService : IThemeService
    {
        public ElementTheme CurrentTheme { get; private set; } = ElementTheme.Default;

        public void ApplyProfileTheme(Profile profile)
        {
            var theme = profile.ThemeMode switch
            {
                ThemeMode.Light => ElementTheme.Light,
                ThemeMode.Dark => ElementTheme.Dark,
                _ => ElementTheme.Default
            };

            CurrentTheme = theme;

            // Get the main window and set its RequestedTheme
            if (Application.Current is App app && app.MainWindow is Window window)
            {
                if (window.Content is FrameworkElement root)
                {
                    root.RequestedTheme = theme;
                }
            }
        }
    }
}
