using System.Drawing;

namespace OOP_Shapes
{
    public class RectangleShape : Shape
    {
        public RectangleShape(int x, int y, int width, int height, Color color)
            : base(x, y, width, height, color)
        {
        }

        public override string GetName()
        {
            return "Rectangle";
        }

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color, 2))
            {
                g.DrawRectangle(pen, X, Y, Width, Height);
            }
        }
    }
}