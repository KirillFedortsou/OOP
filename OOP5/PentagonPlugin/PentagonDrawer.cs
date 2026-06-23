using OOP5;
using System.Drawing;

namespace PentagonPlugin
{
    /// Implements drawing functionality for Pentagon shapes.
    /// This class knows how to render a PentagonShape on a Graphics surface.
    public class PentagonDrawer : IShapeDrawer
    {
        /// Draws the pentagon on the provided graphics surface.
        public void Draw(Graphics g, Shape shape)
        {
            // Verify that the shape is actually a pentagon
            if (shape is PentagonShape pentagon)
            {
                // Create a pen with the shape's color and 2-pixel width
                using (Pen pen = new Pen(pentagon.GetColor(), 2))
                {
                    // Draw the polygon connecting all vertices
                    g.DrawPolygon(pen, pentagon.GetPoints());
                }
            }
        }
    }
}