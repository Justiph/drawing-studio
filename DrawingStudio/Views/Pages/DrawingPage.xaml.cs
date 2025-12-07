using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using DrawingStudio.Data.Models;
using DrawingStudio.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace DrawingStudio.Views.Pages
{
    public sealed partial class DrawingPage : Page
    {
        public DrawingBoardViewModel ViewModel { get; }

        public DrawingPage()
        {
            this.InitializeComponent();

            ViewModel = App.GetService<DrawingBoardViewModel>();
            DataContext = ViewModel;

            // Lắng nghe thay đổi collection để tự redraw
            ViewModel.Shapes.CollectionChanged += Shapes_CollectionChanged;

            this.Loaded += DrawingPage_Loaded;
            this.Unloaded += DrawingPage_Unloaded;   // 👈 auto-save khi rời trang
        }

        // Khi vào trang Drawing
        private async void DrawingPage_Loaded(object sender, RoutedEventArgs e)
        {
            await ViewModel.LoadBoardCommand.ExecuteAsync(null);

            // Đảm bảo mọi shape hiện có đều lắng nghe PropertyChanged
            foreach (var shape in ViewModel.Shapes)
            {
                shape.PropertyChanged -= Shape_PropertyChanged;
                shape.PropertyChanged += Shape_PropertyChanged;
            }

            // Set background theo Board.Background
            var bg = ViewModel.CurrentBoard?.Background;
            if (!string.IsNullOrWhiteSpace(bg))
            {
                DrawingCanvas.Background = ToBrush(bg);
            }

            RedrawAllShapes();
        }

        // Khi rời khỏi trang Drawing (đi trang khác / đóng frame)
        private async void DrawingPage_Unloaded(object sender, RoutedEventArgs e)
        {
            // 👇 Auto-save Board để không mất những hình mới vẽ
            await ViewModel.SaveBoardCommand.ExecuteAsync(null);
        }

        // === Pointer để vẽ ===

        private void DrawingCanvas_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            var point = e.GetCurrentPoint(DrawingCanvas);
            if (!point.Properties.IsLeftButtonPressed)
                return;

            var pos = point.Position;
            ViewModel.BeginShape(pos.X, pos.Y);
            RedrawAllShapes();
        }

        private void DrawingCanvas_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (!e.Pointer.IsInContact)
                return;

            var point = e.GetCurrentPoint(DrawingCanvas);
            var pos = point.Position;

            ViewModel.UpdateCurrentShape(pos.X, pos.Y);
            RedrawAllShapes();
        }

        private void DrawingCanvas_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            var point = e.GetCurrentPoint(DrawingCanvas);
            var pos = point.Position;

            ViewModel.EndCurrentShape(pos.X, pos.Y);
            RedrawAllShapes();
        }

        // === Auto redraw khi collection / properties thay đổi ===

        private void Shapes_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (var item in e.NewItems.OfType<ShapeViewModel>())
                {
                    item.PropertyChanged -= Shape_PropertyChanged;
                    item.PropertyChanged += Shape_PropertyChanged;
                }
            }

            if (e.OldItems != null)
            {
                foreach (var item in e.OldItems.OfType<ShapeViewModel>())
                {
                    item.PropertyChanged -= Shape_PropertyChanged;
                }
            }

            RedrawAllShapes();
        }

        private void Shape_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Bất kỳ thay đổi nào trên shape (StrokeColor, Thickness, FillColor, X/Y…) đều redraw
            RedrawAllShapes();
        }

        // === Vẽ tất cả shapes ===

        private void RedrawAllShapes()
        {
            if (DrawingCanvas == null)
                return;

            DrawingCanvas.Children.Clear();

            foreach (var shape in ViewModel.Shapes)
            {
                switch (shape.Type)
                {
                    case ShapeType.Line:
                        DrawLine(shape);
                        break;
                    case ShapeType.Rectangle:
                        DrawRectangle(shape);
                        break;
                    case ShapeType.Oval:
                        DrawOval(shape);
                        break;
                    case ShapeType.Circle:
                        DrawCircle(shape);
                        break;
                    case ShapeType.Triangle:
                        DrawTriangle(shape);
                        break;
                    case ShapeType.Polygon:
                        DrawPolygon(shape);
                        break;
                }
            }
        }

        private void ApplyStrokeAndFill(ShapeViewModel vm, Shape uiShape, bool allowFill)
        {
            uiShape.Stroke = ToBrush(vm.StrokeColor);
            uiShape.StrokeThickness = vm.StrokeThickness;

            if (!string.IsNullOrWhiteSpace(vm.StrokeStyle) &&
                vm.StrokeStyle.Equals("Dashed", StringComparison.OrdinalIgnoreCase))
            {
                uiShape.StrokeDashArray = new DoubleCollection { 4, 2 };
            }

            if (allowFill && !string.IsNullOrWhiteSpace(vm.FillColor))
            {
                uiShape.Fill = ToBrush(vm.FillColor);
            }
        }

        private void DrawLine(ShapeViewModel shape)
        {
            var line = new Line
            {
                X1 = shape.X1,
                Y1 = shape.Y1,
                X2 = shape.X2,
                Y2 = shape.Y2
            };

            ApplyStrokeAndFill(shape, line, allowFill: false);
            DrawingCanvas.Children.Add(line);
        }

        private void DrawRectangle(ShapeViewModel shape)
        {
            var left = Math.Min(shape.X1, shape.X2);
            var top = Math.Min(shape.Y1, shape.Y2);
            var width = Math.Abs(shape.X2 - shape.X1);
            var height = Math.Abs(shape.Y2 - shape.Y1);

            var rect = new Rectangle
            {
                Width = width,
                Height = height
            };

            ApplyStrokeAndFill(shape, rect, allowFill: true);

            Canvas.SetLeft(rect, left);
            Canvas.SetTop(rect, top);

            DrawingCanvas.Children.Add(rect);
        }

        private void DrawOval(ShapeViewModel shape)
        {
            var left = Math.Min(shape.X1, shape.X2);
            var top = Math.Min(shape.Y1, shape.Y2);
            var width = Math.Abs(shape.X2 - shape.X1);
            var height = Math.Abs(shape.Y2 - shape.Y1);

            var ellipse = new Ellipse
            {
                Width = width,
                Height = height
            };

            ApplyStrokeAndFill(shape, ellipse, allowFill: true);

            Canvas.SetLeft(ellipse, left);
            Canvas.SetTop(ellipse, top);

            DrawingCanvas.Children.Add(ellipse);
        }

        private void DrawCircle(ShapeViewModel shape)
        {
            var dx = shape.X2 - shape.X1;
            var dy = shape.Y2 - shape.Y1;

            var size = Math.Min(Math.Abs(dx), Math.Abs(dy));
            if (size <= 0)
                return;

            double left = shape.X1;
            double top = shape.Y1;

            if (dx < 0) left -= size;
            if (dy < 0) top -= size;

            var circle = new Ellipse
            {
                Width = size,
                Height = size
            };

            ApplyStrokeAndFill(shape, circle, allowFill: true);

            Canvas.SetLeft(circle, left);
            Canvas.SetTop(circle, top);

            DrawingCanvas.Children.Add(circle);
        }

        private void DrawTriangle(ShapeViewModel shape)
        {
            var left = Math.Min(shape.X1, shape.X2);
            var top = Math.Min(shape.Y1, shape.Y2);
            var right = Math.Max(shape.X1, shape.X2);
            var bottom = Math.Max(shape.Y1, shape.Y2);
            var centerX = (left + right) / 2.0;

            var polygon = new Polygon();

            polygon.Points.Add(new Point(centerX, top));      // đỉnh trên
            polygon.Points.Add(new Point(left, bottom));      // góc trái
            polygon.Points.Add(new Point(right, bottom));     // góc phải

            ApplyStrokeAndFill(shape, polygon, allowFill: true);

            DrawingCanvas.Children.Add(polygon);
        }

        private void DrawPolygon(ShapeViewModel shape)
        {
            var left = Math.Min(shape.X1, shape.X2);
            var top = Math.Min(shape.Y1, shape.Y2);
            var right = Math.Max(shape.X1, shape.X2);
            var bottom = Math.Max(shape.Y1, shape.Y2);

            var width = right - left;
            var height = bottom - top;
            var centerX = (left + right) / 2.0;

            var polygon = new Polygon();

            // Một hexagon đơn giản trong bounding box
            polygon.Points.Add(new Point(centerX, top));
            polygon.Points.Add(new Point(right, top + height * 0.25));
            polygon.Points.Add(new Point(right, top + height * 0.75));
            polygon.Points.Add(new Point(centerX, bottom));
            polygon.Points.Add(new Point(left, top + height * 0.75));
            polygon.Points.Add(new Point(left, top + height * 0.25));

            ApplyStrokeAndFill(shape, polygon, allowFill: true);

            DrawingCanvas.Children.Add(polygon);
        }

        // Parse tên màu / mã hex
        private Brush ToBrush(string colorValue)
        {
            if (string.IsNullOrWhiteSpace(colorValue))
                return new SolidColorBrush(Colors.White);

            colorValue = colorValue.Trim();

            // Hex #AARRGGBB hoặc #RRGGBB
            if (colorValue.StartsWith("#"))
            {
                try
                {
                    if (colorValue.Length == 9) // #AARRGGBB
                    {
                        byte a = byte.Parse(colorValue.Substring(1, 2), NumberStyles.HexNumber);
                        byte r = byte.Parse(colorValue.Substring(3, 2), NumberStyles.HexNumber);
                        byte g = byte.Parse(colorValue.Substring(5, 2), NumberStyles.HexNumber);
                        byte b = byte.Parse(colorValue.Substring(7, 2), NumberStyles.HexNumber);

                        var c = Color.FromArgb(a, r, g, b);
                        return new SolidColorBrush(c);
                    }
                    else if (colorValue.Length == 7) // #RRGGBB
                    {
                        byte r = byte.Parse(colorValue.Substring(1, 2), NumberStyles.HexNumber);
                        byte g = byte.Parse(colorValue.Substring(3, 2), NumberStyles.HexNumber);
                        byte b = byte.Parse(colorValue.Substring(5, 2), NumberStyles.HexNumber);

                        var c = Color.FromArgb(255, r, g, b);
                        return new SolidColorBrush(c);
                    }
                }
                catch
                {
                    // nếu lỗi thì fallback xuống tên màu
                }
            }

            // Tên màu đơn giản
            switch (colorValue.ToLowerInvariant())
            {
                case "red":
                    return new SolidColorBrush(Colors.Red);
                case "blue":
                    return new SolidColorBrush(Colors.Blue);
                case "green":
                    return new SolidColorBrush(Colors.Green);
                case "black":
                    return new SolidColorBrush(Colors.Black);
                case "white":
                    return new SolidColorBrush(Colors.White);
                default:
                    return new SolidColorBrush(Colors.White);
            }
        }
    }
}
