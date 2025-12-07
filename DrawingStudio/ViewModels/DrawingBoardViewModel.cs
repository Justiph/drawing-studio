using System.Collections.Generic;
using System.Collections.ObjectModel;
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

        // Current Drawing Board
        private DrawingBoard? _currentBoard;
        public DrawingBoard? CurrentBoard
        {
            get => _currentBoard;
            set => SetProperty(ref _currentBoard, value);
        }

        // Board size for binding to Canvas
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

        // Selected Tool
        private ShapeType _selectedTool = ShapeType.Line;
        public ShapeType SelectedTool
        {
            get => _selectedTool;
            set => SetProperty(ref _selectedTool, value);
        }

        // Stroke Color and Thickness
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

        // Currently drawing shape
        private ShapeViewModel? _currentDrawingShape;

        public IAsyncRelayCommand LoadBoardCommand { get; }

        public DrawingBoardViewModel(IBoardService boardService, IAppState appState)
        {
            _boardService = boardService;
            _appState = appState;

            LoadBoardCommand = new AsyncRelayCommand(LoadBoardAsync);
        }

        private async Task LoadBoardAsync()
        {
            Shapes.Clear();

            if (_appState.CurrentBoardId is not int boardId)
            {
                return;
            }

            var board = await _boardService.GetByIdAsync(boardId);
            if (board == null)
            {
                return;
            }

            CurrentBoard = board;
            BoardWidth = board.Width;
            BoardHeight = board.Height;

            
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

        public IReadOnlyList<ShapeType> ShapeTypes { get; } =
            new List<ShapeType> { ShapeType.Line, ShapeType.Rectangle };

    }
}
