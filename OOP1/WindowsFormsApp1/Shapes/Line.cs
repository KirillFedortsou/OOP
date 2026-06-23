using System.Drawing;

namespace OOP_Shapes
{
    public class Line : Shape
    {
        public Line(int x1, int y1, int x2, int y2, Color color)
            : base(x1, y1, x2 - x1, y2 - y1, color)
        {
        }

        public override string GetName()
        {
            return "Line";
        }

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color, 2))
            {
                g.DrawLine(pen, X, Y, X + Width, Y + Height);
            }
        }
    }
}