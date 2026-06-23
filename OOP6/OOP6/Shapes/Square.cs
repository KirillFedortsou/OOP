using OOP6;
using System.Drawing;

namespace OOP6
{
    // Represents a square, which is a specialized form of a rectangle.
    public class Square : RectangleShape
    {
        public Square(int x, int y, int side, Color color)
            : base(x, y, side, side, color)
        {
        }

        public override string GetName()
        {
            return "Square";
        }
    }
}