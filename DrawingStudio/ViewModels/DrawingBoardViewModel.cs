using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using DrawingStudio.Data.Models;
using DrawingStudio.Services;

namespace DrawingStudio.ViewModels
{
    public class DrawingBoardViewModel : ViewModelBase
    {
        private readonly IBoardService _boardService;
        private readonly IAppState _appState;

        public ObservableCollection<ShapeViewModel> Shapes { get; } = new();

        private DrawingBoard? _currentBoard;
        public DrawingBoard? CurrentBoard
        {
            get => _currentBoard;
            set => SetProperty(ref _currentBoard, value);
        }

        private double _boardWidth = 800;
        public double BoardWidth
        {
            get => _boardWidth;
            set => SetProperty(ref _boardWidth, value);
        }

        private double _boardHeight = 600;
        public double BoardHeight
        {
            get => _boardHeight;
            set => SetProperty(ref _boardHeight, value);
        }

        // Tool
        private ShapeType _selectedTool = ShapeType.Line;
        public ShapeType SelectedTool
        {
            get => _selectedTool;
            set => SetProperty(ref _selectedTool, value);
        }

        public IReadOnlyList<ShapeType> ShapeTypes { get; } =
            new List<ShapeType> { ShapeType.Line, ShapeType.Rectangle };

        // Color + thickness
        public List<string> AvailableColors { get; } = new() { "Black", "Red", "Blue", "Green" };

        private string _selectedColor = "Black";
        public string SelectedColor
        {
            get => _selectedColor;
            set => SetProperty(ref _selectedColor, value);
        }

        private double _strokeThickness = 2;
        public double StrokeThickness
        {
            get => _strokeThickness;
            set => SetProperty(ref _strokeThickness, value);
        }

        private ShapeViewModel? _currentDrawingShape;

        public IAsyncRelayCommand LoadBoardCommand { get; }
        public IAsyncRelayCommand SaveBoardCommand { get; }

        public DrawingBoardViewModel(IBoardService boardService, IAppState appState)
        {
            _boardService = boardService;
            _appState = appState;

            LoadBoardCommand = new AsyncRelayCommand(LoadBoardAsync);
            SaveBoardCommand = new AsyncRelayCommand(SaveBoardAsync);
        }

        private async Task LoadBoardAsync()
        {
            Shapes.Clear();

            if (_appState.CurrentBoardId is not int boardId)
                return;

            var board = await _boardService.GetByIdAsync(boardId);
            if (board == null)
                return;

            CurrentBoard = board;
            BoardWidth = board.Width;
            BoardHeight = board.Height;

            // Map shapes from entity to viewmodel
            if (board.Shapes != null)
            {
                foreach (var s in board.Shapes)
                {
                    Shapes.Add(new ShapeViewModel
                    {
                        Id = s.Id,
                        Type = s.Type,
                        X1 = s.X1,
                        Y1 = s.Y1,
                        X2 = s.X2,
                        Y2 = s.Y2,
                        StrokeColor = s.StrokeColor,
                        StrokeThickness = s.StrokeThickness,
                        StrokeStyle = s.StrokeStyle,
                        FillColor = s.FillColor
                    });
                }
            }
        }

        private async Task SaveBoardAsync()
        {
            if (CurrentBoard == null)
                return;

            var entities = Shapes.Select(vm => new ShapeEntity
            {
                Type = vm.Type,
                X1 = vm.X1,
                Y1 = vm.Y1,
                X2 = vm.X2,
                Y2 = vm.Y2,
                StrokeColor = vm.StrokeColor,
                StrokeThickness = vm.StrokeThickness,
                StrokeStyle = vm.StrokeStyle,
                FillColor = vm.FillColor
            });

            await _boardService.SaveShapesAsync(CurrentBoard.Id, entities);
        }

        // API for drawing shapes

        public void BeginShape(double x, double y)
        {
            var shape = new ShapeViewModel
            {
                Type = SelectedTool,
                X1 = x,
                Y1 = y,
                X2 = x,
                Y2 = y,
                StrokeColor = SelectedColor,
                StrokeThickness = StrokeThickness
            };

            _currentDrawingShape = shape;
            Shapes.Add(shape);
        }

        public void UpdateCurrentShape(double x, double y)
        {
            if (_currentDrawingShape == null)
                return;

            _currentDrawingShape.X2 = x;
            _currentDrawingShape.Y2 = y;
        }

        public void EndCurrentShape(double x, double y)
        {
            if (_currentDrawingShape == null)
                return;

            _currentDrawingShape.X2 = x;
            _currentDrawingShape.Y2 = y;
            _currentDrawingShape = null;
        }
    }
}
