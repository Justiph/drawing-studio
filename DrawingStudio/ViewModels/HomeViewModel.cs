using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using DrawingStudio.Data.Models;
using DrawingStudio.Services;
using DrawingStudio.Services.Navigation;
using DrawingStudio.Views.Pages;

namespace DrawingStudio.ViewModels
{
    public class HomeViewModel : ViewModelBase
    {
        private readonly IProfileService _profileService;
        private readonly IAppState _appState;
        private readonly INavigationService _navigationService;

        public ObservableCollection<Profile> Profiles { get; } = new();

        private Profile? _selectedProfile;
        public Profile? SelectedProfile
        {
            get => _selectedProfile;
            set => SetProperty(ref _selectedProfile, value);
        }

        public IAsyncRelayCommand LoadProfilesCommand { get; }
        public IAsyncRelayCommand CreateProfileCommand { get; }
        public IRelayCommand UseProfileCommand { get; }

        public HomeViewModel(
            IProfileService profileService,
            IAppState appState,
            INavigationService navigationService)
        {
            _profileService = profileService;
            _appState = appState;
            _navigationService = navigationService;

            LoadProfilesCommand = new AsyncRelayCommand(LoadProfilesAsync);
            CreateProfileCommand = new AsyncRelayCommand(CreateProfileAsync);
            UseProfileCommand = new RelayCommand(UseProfile);
        }

        private async Task LoadProfilesAsync()
        {
            Profiles.Clear();
            var profiles = await _profileService.GetAllAsync();
            foreach (var p in profiles)
            {
                Profiles.Add(p);
            }
        }

        private async Task CreateProfileAsync()
        {
            var profile = new Profile
            {
                Name = "New Profile"
            };

            await _profileService.CreateAsync(profile);
            await LoadProfilesAsync();
        }

        private void UseProfile()
        {
            if (SelectedProfile == null)
                return;

            // Save profile in AppState
            _appState.CurrentProfile = SelectedProfile;

            // Navigate to the Board Management screen
            _navigationService.Navigate(typeof(BoardManagerPage));
        }
    }
}
