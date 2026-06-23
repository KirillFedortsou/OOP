using OOP4.PluginCore;
using OOP4;
using System;
using System.Drawing;

namespace PentagonPlugin
{
    /// Plugin that adds Pentagon shape functionality to the main application.
    /// This class serves as the entry point for the plugin system to discover
    /// and integrate the pentagon shape into the editor.
    public class PentagonPlugin : IShapePlugin
    {
        /// Gets the display name shown in the UI shape selector.
        public string ShapeName => "Пятиугольник";

        /// Gets the Type of the shape class this plugin provides.
        /// Used by the factory to register the shape type.
        public Type ShapeType => typeof(PentagonShape);

        /// Creates a pentagon shape from an array of parameters.
        public Shape CreateShape(int[] parameters)
        {
            if (parameters.Length < 3)
                throw new ArgumentException("Pentagon requires 3 parameters: centerX, centerY, radius");

            return new PentagonShape(parameters[0], parameters[1], parameters[2], Color.DarkMagenta);
        }

        /// Creates and returns a drawer capable of rendering pentagon shapes.
        public IShapeDrawer CreateDrawer()
        {
            return new PentagonDrawer();
        }

        /// Draws a preview of the pentagon while the user is dragging the mouse.
        /// This provides visual feedback before the shape is finalized.
        public void DrawPreview(Graphics g, Point start, Point end)
        {
            // Calculate center and radius from drag points
            int centerX = start.X;
            int centerY = start.Y;
            int radius = (int)Math.Sqrt(Math.Pow(end.X - start.X, 2) + Math.Pow(end.Y - start.Y, 2));

            // Don't draw if radius is too small
            if (radius < 5) return;

            // Calculate pentagon vertices
            Point[] points = new Point[5];
            double angle = -Math.PI / 2; // Start from top
            double angleStep = 2 * Math.PI / 5; // 72 degrees

            for (int i = 0; i < 5; i++)
            {
                points[i] = new Point(
                    centerX + (int)(radius * Math.Cos(angle)),
                    centerY + (int)(radius * Math.Sin(angle))
                );
                angle += angleStep;
            }

            // Draw preview with dashed gray line
            using (Pen pen = new Pen(Color.Gray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            {
                g.DrawPolygon(pen, points);
            }
        }

        /// Converts user drag gesture into parameters for shape creation.
        public int[] CalculateParameters(Point start, Point end)
        {
            int centerX = start.X;
            int centerY = start.Y;
            // Calculate radius as distance from start to end
            int radius = (int)Math.Sqrt(Math.Pow(end.X - start.X, 2) + Math.Pow(end.Y - start.Y, 2));

            return new int[] { centerX, centerY, radius };
        }
    }
}