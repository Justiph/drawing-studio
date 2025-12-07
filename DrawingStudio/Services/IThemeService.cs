using DrawingStudio.Data.Models;
using Microsoft.UI.Xaml;

namespace DrawingStudio.Services
{
    public interface IThemeService
    {
        ElementTheme CurrentTheme { get; }
        void ApplyProfileTheme(Profile profile);
    }
}
