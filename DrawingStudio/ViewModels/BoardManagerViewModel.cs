using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using DrawingStudio.Data.Models;
using DrawingStudio.Services;
using DrawingStudio.Services.Navigation;
using DrawingStudio.Views.Pages;

namespace DrawingStudio.ViewModels
{
    public class BoardManagerViewModel : ViewModelBase
    {
        private readonly IBoardService _boardService;
        private readonly IAppState _appState;
        private readonly INavigationService _navigationService;

        public ObservableCollection<DrawingBoard> Boards { get; } = new();

        private DrawingBoard? _selectedBoard;
        public DrawingBoard? SelectedBoard
        {
            get => _selectedBoard;
            set => SetProperty(ref _selectedBoard, value);
        }

        public IAsyncRelayCommand LoadBoardsCommand { get; }
        public IAsyncRelayCommand CreateBoardCommand { get; }
        public IRelayCommand OpenBoardCommand { get; }
        public IAsyncRelayCommand DeleteBoardCommand { get; }     
        public IAsyncRelayCommand SaveBoardInfoCommand { get; }  

        public BoardManagerViewModel(
            IBoardService boardService,
            IAppState appState,
            INavigationService navigationService)
        {
            _boardService = boardService;
            _appState = appState;
            _navigationService = navigationService;

            LoadBoardsCommand = new AsyncRelayCommand(LoadBoardsAsync);
            CreateBoardCommand = new AsyncRelayCommand(CreateBoardAsync);
            OpenBoardCommand = new RelayCommand(OpenBoard);
            DeleteBoardCommand = new AsyncRelayCommand(DeleteBoardAsync);
            SaveBoardInfoCommand = new AsyncRelayCommand(SaveBoardInfoAsync);
        }

        private async Task LoadBoardsAsync()
        {
            Boards.Clear();

            if (_appState.CurrentProfileId is not int profileId)
                return;

            var boards = await _boardService.GetByProfileAsync(profileId);
            foreach (var b in boards)
            {
                Boards.Add(b);
            }
        }

        private async Task CreateBoardAsync()
        {
            if (_appState.CurrentProfileId is not int profileId)
                return;

            var profile = _appState.CurrentProfile;

            var board = new DrawingBoard
            {
                Name = "New Board",
                Width = profile?.DefaultBoardWidth ?? 800,
                Height = profile?.DefaultBoardHeight ?? 600,
                Background = profile?.DefaultBackground ?? "#FFFFFFFF",
                ProfileId = profileId
            };

            await _boardService.CreateAsync(board);
            await LoadBoardsAsync();
        }

        private void OpenBoard()
        {
            if (SelectedBoard == null)
                return;

            _appState.CurrentBoardId = SelectedBoard.Id;
            _navigationService.Navigate(typeof(DrawingPage));
        }

        private async Task DeleteBoardAsync()
        {
            if (SelectedBoard == null)
                return;

            await _boardService.DeleteAsync(SelectedBoard.Id);

            // If deleting the current board, clear AppState
            if (_appState.CurrentBoardId == SelectedBoard.Id)
            {
                _appState.CurrentBoardId = null;
            }

            await LoadBoardsAsync();
        }

        private async Task SaveBoardInfoAsync()
        {
            if (SelectedBoard == null)
                return;

            await _boardService.UpdateAsync(SelectedBoard);
        }
    }
}
