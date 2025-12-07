using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrawingStudio.Data.Models
{
    public enum ShapeType
    {
        Line = 0,
        Rectangle = 1,
        Oval = 2,
        Circle = 3,
        Triangle = 4,
        Polygon = 5
    }

    public enum ThemeMode
    {
        System,
        Light,
        Dark
    }
}