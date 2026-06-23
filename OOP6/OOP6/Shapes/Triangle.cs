using OOP6;
using System.Drawing;

namespace OOP6
{
    // Represents a triangle shape.
    public class Triangle : Shape
    {
        private Point[] _points;

        public Triangle(int x, int y, int side, Color color)
            : base(x, y, side, side, color)
        {
            _points = new Point[]
            {
                new Point(x, y),
                new Point(x + side, y),
                new Point(x + side / 2, y - side)
            };
        }

        public Point[] GetPoints() => _points;

        public override string GetName()
        {
            return "Triangle";
        }
    }
}