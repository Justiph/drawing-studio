using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using DrawingStudio.Data.Models;
using DrawingStudio.Services;

namespace DrawingStudio.ViewModels
{
    public class TemplateManagerViewModel : ViewModelBase
    {
        private readonly ITemplateService _templateService;
        private readonly IBoardService _boardService;
        private readonly IAppState _appState;

        public ObservableCollection<ShapeTemplate> Templates { get; } = new();

        private ShapeTemplate? _selectedTemplate;
        public ShapeTemplate? SelectedTemplate
        {
            get => _selectedTemplate;
            set => SetProperty(ref _selectedTemplate, value);
        }

        public IAsyncRelayCommand LoadTemplatesCommand { get; }
        public IAsyncRelayCommand DeleteTemplateCommand { get; }
        public IAsyncRelayCommand AddTemplateToBoardCommand { get; }

        public TemplateManagerViewModel(
            ITemplateService templateService,
            IBoardService boardService,
            IAppState appState)
        {
            _templateService = templateService;
            _boardService = boardService;
            _appState = appState;

            LoadTemplatesCommand = new AsyncRelayCommand(LoadTemplatesAsync);
            DeleteTemplateCommand = new AsyncRelayCommand(DeleteTemplateAsync);
            AddTemplateToBoardCommand = new AsyncRelayCommand(AddTemplateToBoardAsync);
        }

        private async Task LoadTemplatesAsync()
        {
            Templates.Clear();
            var templates = await _templateService.GetAllAsync();
            foreach (var t in templates)
            {
                Templates.Add(t);
            }
        }

        private async Task DeleteTemplateAsync()
        {
            if (SelectedTemplate == null)
                return;

            await _templateService.DeleteAsync(SelectedTemplate.Id);
            await LoadTemplatesAsync();
        }

        private async Task AddTemplateToBoardAsync()
        {
            if (SelectedTemplate == null)
                return;

            if (_appState.CurrentBoardId is not int boardId)
                return; // no board selected

            // Get current board shapes
            var board = await _boardService.GetByIdAsync(boardId);
            if (board == null)
                return;

            var existing = board.Shapes?.Select(s => new ShapeEntity
            {
                Type = s.Type,
                X1 = s.X1,
                Y1 = s.Y1,
                X2 = s.X2,
                Y2 = s.Y2,
                StrokeColor = s.StrokeColor,
                StrokeThickness = s.StrokeThickness,
                StrokeStyle = s.StrokeStyle,
                FillColor = s.FillColor
            }).ToList() ?? new System.Collections.Generic.List<ShapeEntity>();

            // Get the first shape from the template and add it to the board at a default position
            var firstShape = SelectedTemplate.Shapes.FirstOrDefault();
            if (firstShape != null)
            {
                existing.Add(new ShapeEntity
                {
                    Type = firstShape.Type,
                    X1 = 100,
                    Y1 = 100,
                    X2 = 200,
                    Y2 = 200,
                    StrokeColor = firstShape.StrokeColor,
                    StrokeThickness = firstShape.StrokeThickness,
                    StrokeStyle = firstShape.StrokeStyle,
                    FillColor = firstShape.FillColor
                });
            }

            await _boardService.SaveShapesAsync(boardId, existing);
        }
    }
}
