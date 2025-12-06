using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DrawingStudio.Data.Models
{
    public class DrawingBoard
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public double Width { get; set; }
        public double Height { get; set; }

        public string Background { get; set; } = "#FFFFFFFF";

        public int ProfileId { get; set; }
        public Profile Profile { get; set; } = null!;

        public ICollection<ShapeEntity> Shapes { get; set; } = new List<ShapeEntity>();
    }
}
