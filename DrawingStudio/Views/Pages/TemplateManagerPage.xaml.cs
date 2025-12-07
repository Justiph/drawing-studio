using Microsoft.UI.Xaml.Controls;

namespace DrawingStudio.Views.Pages
{
    public sealed partial class TemplateManagerPage : Page
    {
        public TemplateManagerPage()
        {
            this.InitializeComponent();
            DataContext = App.GetService<DrawingStudio.ViewModels.TemplateManagerViewModel>();
        }
    }
}
