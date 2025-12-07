using System;
using System.Linq;
using DrawingStudio.Data.Models;
using DrawingStudio.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using System.Globalization;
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

            this.Loaded += DrawingPage_Loaded;
        }

        private async void DrawingPage_Loaded(object sender, RoutedEventArgs e)
        {
            await ViewModel.LoadBoardCommand.ExecuteAsync(null);
            // Set background with Board.Background (if available)
            var bg = ViewModel.CurrentBoard?.Background;
            if (!string.IsNullOrWhiteSpace(bg))
            {
                DrawingCanvas.Background = ToBrush(bg);
            }
            RedrawAllShapes();
        }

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

        private void RedrawAllShapes()
        {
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
                        // for Oval/Circle/Triangle/Polygon
                }
            }
        }

        private void DrawLine(ShapeViewModel shape)
        {
            var line = new Line
            {
                X1 = shape.X1,
                Y1 = shape.Y1,
                X2 = shape.X2,
                Y2 = shape.Y2,
                StrokeThickness = shape.StrokeThickness,
                Stroke = ToBrush(shape.StrokeColor)
            };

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
                Height = height,
                StrokeThickness = shape.StrokeThickness,
                Stroke = ToBrush(shape.StrokeColor),
                Fill = null 
            };

            Canvas.SetLeft(rect, left);
            Canvas.SetTop(rect, top);

            DrawingCanvas.Children.Add(rect);
        }

        private Brush ToBrush(string colorValue)
        {
            if (string.IsNullOrWhiteSpace(colorValue))
                return new SolidColorBrush(Colors.White);

            colorValue = colorValue.Trim();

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
                    // if parsing fails, fallback to white
                }
            }

            // 2) Support for simple color names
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
                    // if parsing fails, fallback to white
                    return new SolidColorBrush(Colors.White);
            }
        }

    }
}
