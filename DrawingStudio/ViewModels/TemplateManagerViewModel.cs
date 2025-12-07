using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using DrawingStudio.Data.Models;
using DrawingStudio.Services;
using DrawingStudio.Services.Navigation;
using DrawingStudio.Views.Pages;

namespace DrawingStudio.ViewModels
{
    public class TemplateManagerViewModel : ViewModelBase
    {
        private readonly ITemplateService _templateService;
        private readonly IBoardService _boardService;
        private readonly IAppState _appState;
        private readonly INavigationService _navigationService;

        public ObservableCollection<ShapeTemplate> Templates { get; } = new();
        public ObservableCollection<ShapeEntity> TemplateShapes { get; } = new();

        private ShapeTemplate? _selectedTemplate;
        public ShapeTemplate? SelectedTemplate
        {
            get => _selectedTemplate;
            set
            {
                if (SetProperty(ref _selectedTemplate, value))
                {
                    LoadShapesForSelectedTemplate();
                }
            }
        }

        private ShapeEntity? _selectedTemplateShape;
        public ShapeEntity? SelectedTemplateShape
        {
            get => _selectedTemplateShape;
            set => SetProperty(ref _selectedTemplateShape, value);
        }

        public IAsyncRelayCommand LoadTemplatesCommand { get; }
        public IAsyncRelayCommand DeleteTemplateCommand { get; }
        public IAsyncRelayCommand AddTemplateToBoardCommand { get; }
        public IAsyncRelayCommand DeleteTemplateShapeCommand { get; }
        public IRelayCommand OpenCurrentBoardCommand { get; }

        public TemplateManagerViewModel(
            ITemplateService templateService,
            IBoardService boardService,
            IAppState appState,
            INavigationService navigationService)
        {
            _templateService = templateService;
            _boardService = boardService;
            _appState = appState;
            _navigationService = navigationService;

            LoadTemplatesCommand = new AsyncRelayCommand(LoadTemplatesAsync);
            DeleteTemplateCommand = new AsyncRelayCommand(DeleteTemplateAsync);
            AddTemplateToBoardCommand = new AsyncRelayCommand(AddTemplateToBoardAsync);
            DeleteTemplateShapeCommand = new AsyncRelayCommand(DeleteTemplateShapeAsync);
            OpenCurrentBoardCommand = new RelayCommand(OpenCurrentBoard);
        }

        private async Task LoadTemplatesAsync()
        {
            Templates.Clear();
            TemplateShapes.Clear();

            var templates = await _templateService.GetAllAsync();
            foreach (var t in templates)
            {
                Templates.Add(t);
            }

            if (Templates.Any())
            {
                SelectedTemplate = Templates.First();
            }
        }

        private void LoadShapesForSelectedTemplate()
        {
            TemplateShapes.Clear();
            if (SelectedTemplate?.Shapes != null)
            {
                foreach (var s in SelectedTemplate.Shapes)
                {
                    TemplateShapes.Add(s);
                }
            }
        }

        private async Task DeleteTemplateAsync()
        {
            if (SelectedTemplate == null)
                return;

            var id = SelectedTemplate.Id;
            await _templateService.DeleteAsync(id);
            await LoadTemplatesAsync();
        }

        private async Task AddTemplateToBoardAsync()
        {
            if (SelectedTemplate == null)
                return;

            if (_appState.CurrentBoardId is not int boardId)
                return;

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

            // Thêm TẤT CẢ shapes trong template vào board
            if (SelectedTemplate.Shapes != null)
            {
                int offset = 0;
                foreach (var tmplShape in SelectedTemplate.Shapes)
                {
                    existing.Add(new ShapeEntity
                    {
                        Type = tmplShape.Type,
                        X1 = tmplShape.X1 + offset * 10,
                        Y1 = tmplShape.Y1 + offset * 10,
                        X2 = tmplShape.X2 + offset * 10,
                        Y2 = tmplShape.Y2 + offset * 10,
                        StrokeColor = tmplShape.StrokeColor,
                        StrokeThickness = tmplShape.StrokeThickness,
                        StrokeStyle = tmplShape.StrokeStyle,
                        FillColor = tmplShape.FillColor
                    });

                    offset++;
                }
            }

            await _boardService.SaveShapesAsync(boardId, existing);
        }

        private async Task DeleteTemplateShapeAsync()
        {
            if (SelectedTemplate == null || SelectedTemplateShape == null)
                return;

            var templateId = SelectedTemplate.Id;
            var shapeId = SelectedTemplateShape.Id;

            await _templateService.DeleteShapeAsync(shapeId);

            // Reload templates và re-select template cũ
            await LoadTemplatesAsync();
            SelectedTemplate = Templates.FirstOrDefault(t => t.Id == templateId);
        }

        private void OpenCurrentBoard()
        {
            if (_appState.CurrentBoardId != null)
            {
                _navigationService.Navigate(typeof(DrawingPage));
            }
        }
    }
}
