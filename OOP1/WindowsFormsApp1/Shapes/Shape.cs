using System;
using System.Drawing;

namespace OOP_Shapes
{
    public abstract class Shape
    {
        protected int X { get; set; }
        protected int Y { get; set; }
        protected int Width { get; set; }
        protected int Height { get; set; }
        protected Color Color { get; set; }

        protected Shape(int x, int y, int width, int height, Color color)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Color = color;
        }

        public virtual string GetName()
        {
            return "Shape";
        }

        public abstract void Draw(Graphics g);

        public override string ToString()
        {
            return $"{GetName()}(X:{X}, Y:{Y}, W:{Width}, H:{Height}, Color:{Color.Name})";
        }
    }
}