using System.Drawing;

namespace OOP_Shapes
{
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

        public override string GetName()
        {
            return "Triangle";
        }

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color, 2))
            {
                g.DrawPolygon(pen, _points);
            }
        }
    }
}