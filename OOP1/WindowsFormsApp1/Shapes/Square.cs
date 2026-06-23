using System.Drawing;

namespace OOP_Shapes
{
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