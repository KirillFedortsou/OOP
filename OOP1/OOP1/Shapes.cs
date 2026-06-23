using System.Drawing;

namespace FiguresLibrary
{
    /// <summary>
    /// Класс "Отрезок" (линия).
    /// </summary>
    public class Line : Shape
    {
        public Line(int x1, int y1, int x2, int y2, Color color)
            : base(x1, y1, x2 - x1, y2 - y1, color) { }

        public override string GetName() => "Line";

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color))
            {
                g.DrawLine(pen, X, Y, X + Width, Y + Height);
            }
        }
    }

    /// <summary>
    /// Класс "Прямоугольник".
    /// </summary>
    public class RectangleShape : Shape
    {
        public RectangleShape(int x, int y, int width, int height, Color color)
            : base(x, y, width, height, color) { }

        public override string GetName() => "Rectangle";

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color))
            {
                g.DrawRectangle(pen, X, Y, Width, Height);
            }
        }
    }

    /// <summary>
    /// Класс "Квадрат" (частный случай прямоугольника).
    /// </summary>
    public class Square : RectangleShape
    {
        public Square(int x, int y, int side, Color color)
            : base(x, y, side, side, color) { }

        public override string GetName() => "Square";
    }

    /// <summary>
    /// Класс "Эллипс".
    /// </summary>
    public class Ellipse : Shape
    {
        public Ellipse(int x, int y, int width, int height, Color color)
            : base(x, y, width, height, color) { }

        public override string GetName() => "Ellipse";

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color))
            {
                g.DrawEllipse(pen, X, Y, Width, Height);
            }
        }
    }

    /// <summary>
    /// Класс "Окружность" (частный случай эллипса).
    /// </summary>
    public class Circle : Ellipse
    {
        public Circle(int x, int y, int radius, Color color)
            : base(x, y, radius * 2, radius * 2, color) { }

        public override string GetName() => "Circle";
    }

    /// <summary>
    /// Класс "Треугольник" (произвольный, реализован через ломаную линию).
    /// </summary>
    public class Triangle : Shape
    {
        // Для простоты храним три точки относительно базовой (X,Y)
        private Point[] _points;

        public Triangle(int x, int y, int sideLength, Color color)
            : base(x, y, sideLength, sideLength, color)
        {
            // Пример равностороннего треугольника
            _points = new Point[]
            {
                new Point(x, y), // Вершина 1
                new Point(x + sideLength, y), // Вершина 2
                new Point(x + sideLength / 2, y - sideLength) // Вершина 3
            };
        }

        public override string GetName() => "Triangle";

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color))
            {
                g.DrawPolygon(pen, _points);
            }
        }
    }
}