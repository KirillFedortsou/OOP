using System.Drawing;

namespace OOP_Shapes
{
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

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color, 2))
            {
                g.DrawEllipse(pen, X, Y, Width, Height);
            }
        }
    }
}