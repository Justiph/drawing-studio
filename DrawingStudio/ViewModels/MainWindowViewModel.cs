using DrawingStudio.Services.Navigation;

namespace DrawingStudio.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;

        public MainWindowViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        public bool CanGoBack => _navigationService.CanGoBack;
    }
}
