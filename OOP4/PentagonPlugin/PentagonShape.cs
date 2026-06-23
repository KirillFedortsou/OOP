using OOP4;
using System;
using System.Drawing;

namespace PentagonPlugin
{
    /// Represents a regular pentagon shape.
    /// A pentagon is a five-sided polygon inscribed in a circle.
    public class PentagonShape : Shape
    {
        private Point[] _points;

        /// Creates a pentagon with the specified center, radius and color.
        public PentagonShape(int centerX, int centerY, int radius, Color color)
            : base(centerX - radius, centerY - radius, radius * 2, radius * 2, color)
        {
            CalculatePoints(centerX, centerY, radius);
        }

        /// Calculates the five vertices of the pentagon.
        /// Vertices are evenly distributed on a circle.
        private void CalculatePoints(int centerX, int centerY, int radius)
        {
            _points = new Point[5];
            double angle = -Math.PI / 2; // Start from top (12 o'clock position)
            double angleStep = 2 * Math.PI / 5; // 72 degrees between vertices

            for (int i = 0; i < 5; i++)
            {
                _points[i] = new Point(
                    centerX + (int)(radius * Math.Cos(angle)),
                    centerY + (int)(radius * Math.Sin(angle))
                );
                angle += angleStep;
            }
        }

        /// Gets the array of vertices that define the pentagon.
        public Point[] GetPoints() => _points;

        /// Returns the name identifier for this shape type.
        public override string GetName()
        {
            return "Pentagon";
        }
    }
}