using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DrawingStudio.Models
{
    public class Profile
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Lưu dưới dạng string để cho đơn giản
        public ThemeMode ThemeMode { get; set; } = ThemeMode.System;

        public double DefaultBoardWidth { get; set; } = 800;
        public double DefaultBoardHeight { get; set; } = 600;

        public string DefaultBackground { get; set; } = "#FFFFFFFF";

        public string DefaultStrokeColor { get; set; } = "#FF000000";
        public double DefaultStrokeThickness { get; set; } = 2;
        public string DefaultStrokeStyle { get; set; } = "Solid"; // Solid/Dash/Dot

        public ICollection<DrawingBoard> Boards { get; set; } = new List<DrawingBoard>();
    }
}
