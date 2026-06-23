using System;
using System.Drawing;

namespace OOP6
{
    // Abstract base class for all geometric shapes.
    // Defines the common interface and properties that all shapes must implement.
    public abstract class Shape
    {
        // Properties to store the position and dimensions of the shape's bounding rectangle.
        protected int X { get; set; }
        protected int Y { get; set; }
        protected int Width { get; set; }
        protected int Height { get; set; }
        protected Color Color { get; set; }

        // Constructor to initialize the base properties.
        protected Shape(int x, int y, int width, int height, Color color)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Color = color;
        }

        // Returns the name of the shape. Can be overridden by derived classes.
        public virtual string GetName()
        {
            return "Shape";
        }

        // Getters for accessing coordinates and dimensions
        public int GetX() => X;
        public int GetY() => Y;
        public int GetWidth() => Width;
        public int GetHeight() => Height;
        public Color GetColor() => Color;

        // Provides a formatted string representation of the shape for display and logging.
        public override string ToString()
        {
            return $"{GetName()}(X:{X}, Y:{Y}, W:{Width}, H:{Height}, Color:{Color.Name})";
        }
    }
}