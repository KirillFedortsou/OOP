using System;
using System.Drawing;

namespace FiguresLibrary
{
    /// <summary>
    /// Абстрактный класс, представляющий геометрическую фигуру.
    /// </summary>
    public abstract class Shape
    {
        // Защищенные поля (координаты и размеры)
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

        /// <summary>
        /// Виртуальный метод для получения имени фигуры.
        /// </summary>
        public virtual string GetName() => "Shape";

        /// <summary>
        /// Абстрактный метод для рисования фигуры. Должен быть реализован в потомках.
        /// </summary>
        public abstract void Draw(Graphics g);

        /// <summary>
        /// Метод для текстового представления фигуры (на случай отсутствия графики).
        /// </summary>
        public override string ToString()
        {
            return $"{GetName()}(X:{X}, Y:{Y}, W:{Width}, H:{Height})";
        }
    }
}