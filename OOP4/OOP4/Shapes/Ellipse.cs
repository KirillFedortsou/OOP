using OOP4;
using System.Drawing;

namespace OOP4
{
    // Represents an ellipse shape.
    public class Ellipse : Shape
    {
        public Ellipse(int x, int y, int width, int height, Color color)
            : base(x, y, width, height, color)
        {
        }

        public override string GetName()
        {
            return "Ellipse";
        }
    }
}