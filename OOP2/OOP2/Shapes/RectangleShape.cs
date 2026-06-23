using OOP2;
using System.Drawing;

namespace OOP2
{
    // Represents a rectangle shape.
    public class RectangleShape : Shape
    {
        public RectangleShape(int x, int y, int width, int height, Color color)
            : base(x, y, width, height, color)
        {
        }

        public override string GetName()
        {
            return "Rectangle";
        }
    }
}