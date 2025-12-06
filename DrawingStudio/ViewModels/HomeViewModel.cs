using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using DrawingStudio.Data.Models;
using DrawingStudio.Services;

namespace DrawingStudio.ViewModels
{
    public class HomeViewModel : ViewModelBase
    {
        private readonly IProfileService _profileService;

        public ObservableCollection<Profile> Profiles { get; } = new();

        private Profile? _selectedProfile;
        public Profile? SelectedProfile
        {
            get => _selectedProfile;
            set => SetProperty(ref _selectedProfile, value);
        }

        public IAsyncRelayCommand LoadProfilesCommand { get; }
        public IAsyncRelayCommand CreateProfileCommand { get; }

        public HomeViewModel(IProfileService profileService)
        {
            _profileService = profileService;

            LoadProfilesCommand = new AsyncRelayCommand(LoadProfilesAsync);
            CreateProfileCommand = new AsyncRelayCommand(CreateProfileAsync);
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
    }
}
