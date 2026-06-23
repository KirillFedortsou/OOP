using System.Drawing;

namespace OOP_Shapes
{
    public class Circle : Ellipse
    {
        public Circle(int x, int y, int radius, Color color)
            : base(x, y, radius * 2, radius * 2, color)
        {
        }

        public override string GetName()
        {
            return "Circle";
        }
    }
}