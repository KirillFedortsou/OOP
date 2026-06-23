using OOP3;
using System.Drawing;

namespace OOP3
{
    // Represents a circle, which is a specialized form of an ellipse.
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