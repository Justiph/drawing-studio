using CommunityToolkit.Mvvm.ComponentModel;
using DrawingStudio.Data.Models;

namespace DrawingStudio.ViewModels
{
    public class ShapeViewModel : ObservableObject
    {
        public int? Id { get; set; }

        // Type: Line, Rectangle, ...
        public ShapeType Type { get; set; }

        // canvas coordinates
        private double _x1;
        public double X1
        {
            get => _x1;
            set => SetProperty(ref _x1, value);
        }

        private double _y1;
        public double Y1
        {
            get => _y1;
            set => SetProperty(ref _y1, value);
        }

        private double _x2;
        public double X2
        {
            get => _x2;
            set => SetProperty(ref _x2, value);
        }

        private double _y2;
        public double Y2
        {
            get => _y2;
            set => SetProperty(ref _y2, value);
        }

        // Drawing attributes
        public string StrokeColor { get; set; } = "Black"; 
        public double StrokeThickness { get; set; } = 2;
        public string StrokeStyle { get; set; } = "Solid";
        public string? FillColor { get; set; }


        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
    }
}
