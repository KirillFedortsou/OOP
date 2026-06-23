using OOP4;
using System.Drawing;

namespace OOP4
{
    // Represents a line shape.
    public class Line : Shape
    {
        private int _x2, _y2;
        public Line(int x1, int y1, int x2, int y2, Color color)
            : base(x1, y1, x2 - x1, y2 - y1, color)
        {
            _x2 = x2;
            _y2 = y2;
        }

        public int GetX1() => X;
        public int GetY1() => Y;
        public int GetX2() => _x2;
        public int GetY2() => _y2;

        public override string GetName()
        {
            return "Line";
        }
    }
}