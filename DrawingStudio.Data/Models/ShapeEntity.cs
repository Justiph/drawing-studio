using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrawingStudio.Data.Models
{
    public class ShapeEntity
    {
        public int Id { get; set; }

        public ShapeType Type { get; set; }

        // Toạ độ đơn giản: 2 điểm góc, đủ cho line/rect/oval/circle
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }

        // Polygon / triangle 
        public string? PointsJson { get; set; }

        public string StrokeColor { get; set; } = "#FF000000";
        public double StrokeThickness { get; set; } = 2;
        public string StrokeStyle { get; set; } = "Solid"; // Solid/Dash/Dot

        public string? FillColor { get; set; }

        // Board 
        public int? BoardId { get; set; }
        public DrawingBoard? Board { get; set; }

        // Template
        public int? TemplateId { get; set; }
        public ShapeTemplate? Template { get; set; }
    }
}
