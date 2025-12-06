using DrawingStudio.Data.Models;

namespace DrawingStudio.Services
{
    public class AppState : IAppState
    {
        private Profile? _currentProfile;

        public Profile? CurrentProfile
        {
            get => _currentProfile;
            set
            {
                _currentProfile = value;
                CurrentProfileId = value?.Id;
            }
        }

        public int? CurrentProfileId { get; private set; }

        public int? CurrentBoardId { get; set; }
    }
}
