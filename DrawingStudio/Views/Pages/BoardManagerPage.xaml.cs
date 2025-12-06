using Microsoft.UI.Xaml.Controls;

namespace DrawingStudio.Views.Pages
{
    public sealed partial class BoardManagerPage : Page
    {
        public BoardManagerPage()
        {
            this.InitializeComponent();
            DataContext = App.GetService<DrawingStudio.ViewModels.BoardManagerViewModel>();
        }
    }
}
