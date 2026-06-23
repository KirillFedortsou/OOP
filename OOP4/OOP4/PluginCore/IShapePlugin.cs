using OOP4;
using System;
using System.Drawing;

namespace OOP4.PluginCore
{   
    /// Interface that all shape plugins must implement.
    /// This allows the main application to load and use custom shapes dynamically.
    public interface IShapePlugin
    {
        /// Gets the display name of the shape in Russian (for UI).
        string ShapeName { get; }

        /// Gets the type of the shape class that this plugin provides.
        Type ShapeType { get; }

        /// Creates a new instance of the shape with the given parameters.
        Shape CreateShape(int[] parameters);

        /// Creates and returns a drawer for this shape type.
        IShapeDrawer CreateDrawer();

        /// Draws a preview outline of the shape during mouse drag.
        void DrawPreview(Graphics g, Point start, Point end);

        /// Calculates the parameters needed to create the shape based on drag points.
        int[] CalculateParameters(Point start, Point end);
    }
}