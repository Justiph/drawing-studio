using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DrawingStudio.Data.Models
{
    public class ShapeTemplate
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<ShapeEntity> Shapes { get; set; } = new List<ShapeEntity>();
    }
}
