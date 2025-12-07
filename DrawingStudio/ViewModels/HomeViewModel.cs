using CommunityToolkit.Mvvm.Input;
using DrawingStudio.Data.Models;
using DrawingStudio.Services;
using DrawingStudio.Services.Navigation;
using DrawingStudio.Views.Pages;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace DrawingStudio.ViewModels
{
    public class HomeViewModel : ViewModelBase
    {
        private readonly IProfileService _profileService;
        private readonly IAppState _appState;
        private readonly INavigationService _navigationService;
        private readonly IThemeService _themeService;

        public ObservableCollection<Profile> Profiles { get; } = new();

        private Profile? _selectedProfile;
        public Profile? SelectedProfile
        {
            get => _selectedProfile;
            set => SetProperty(ref _selectedProfile, value);
        }

        // Theme modes for ComboBox
        public IReadOnlyList<ThemeMode> ThemeModes { get; } =
            new[] { ThemeMode.System, ThemeMode.Light, ThemeMode.Dark };

        public IAsyncRelayCommand LoadProfilesCommand { get; }
        public IAsyncRelayCommand CreateProfileCommand { get; }
        public IRelayCommand UseProfileCommand { get; }
        public IAsyncRelayCommand SaveProfileCommand { get; }
        public IAsyncRelayCommand DeleteProfileCommand { get; }  


        public HomeViewModel(
            IProfileService profileService,
            IAppState appState,
            INavigationService navigationService,
            IThemeService themeService)
        {
            _profileService = profileService;
            _appState = appState;
            _navigationService = navigationService;
            _themeService = themeService;

            LoadProfilesCommand = new AsyncRelayCommand(LoadProfilesAsync);
            CreateProfileCommand = new AsyncRelayCommand(CreateProfileAsync);
            UseProfileCommand = new RelayCommand(UseProfile);
            SaveProfileCommand = new AsyncRelayCommand(SaveProfileAsync);
            DeleteProfileCommand = new AsyncRelayCommand(DeleteProfileAsync);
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

            // Apply theme with profile
            _themeService.ApplyProfileTheme(SelectedProfile);

            // Navigate to the Board Management screen
            _navigationService.Navigate(typeof(BoardManagerPage));
        }

        private async Task SaveProfileAsync()
        {
            if (SelectedProfile == null)
                return;

            await _profileService.UpdateAsync(SelectedProfile);

            // If this profile is currently the active profile, update AppState + theme
            if (_appState.CurrentProfileId == SelectedProfile.Id)
            {
                _appState.CurrentProfile = SelectedProfile;
                _themeService.ApplyProfileTheme(SelectedProfile);
            }
        }

        private async Task DeleteProfileAsync()
        {
            if (SelectedProfile == null)
                return;

            var id = SelectedProfile.Id;

            // Delete profile in DB
            await _profileService.DeleteAsync(id);

            // If using this profile, clear state
            if (_appState.CurrentProfileId == id)
            {
                _appState.CurrentProfile = null;
                _appState.CurrentBoardId = null;
            }

            // Load the profile list again
            await LoadProfilesAsync();
        }
    }
}
