using System;
using System.Drawing;
using System.Collections.Generic;
using OOP4;

namespace OOP4
{
    // Interface for the figure drawer
    public interface IShapeDrawer
    {
        void Draw(Graphics g, Shape shape);
    }

    // Line drawer
    public class LineDrawer : IShapeDrawer
    {
        public void Draw(Graphics g, Shape shape)
        {
            if (shape is Line line)
            {
                using (Pen pen = new Pen(line.GetColor(), 2))
                {
                    g.DrawLine(pen, line.GetX1(), line.GetY1(), line.GetX2(), line.GetY2());
                }
            }
        }
    }

    // Rectangle drawer
    public class RectangleDrawer : IShapeDrawer
    {
        public void Draw(Graphics g, Shape shape)
        {
            using (Pen pen = new Pen(shape.GetColor(), 2))
            {
                g.DrawRectangle(pen, shape.GetX(), shape.GetY(), shape.GetWidth(), shape.GetHeight());
            }
        }
    }

    // Ellipse Drawer
    public class EllipseDrawer : IShapeDrawer
    {
        public void Draw(Graphics g, Shape shape)
        {
            using (Pen pen = new Pen(shape.GetColor(), 2))
            {
                g.DrawEllipse(pen, shape.GetX(), shape.GetY(), shape.GetWidth(), shape.GetHeight());
            }
        }
    }

    // Triangle Drawer
    public class TriangleDrawer : IShapeDrawer
    {
        public void Draw(Graphics g, Shape shape)
        {
            if (shape is Triangle triangle)
            {
                using (Pen pen = new Pen(shape.GetColor(), 2))
                {
                    g.DrawPolygon(pen, triangle.GetPoints());
                }
            }
        }
    }

    /// Factory for creating and managing shape drawers.
    /// Supports dynamic registration of drawers for plugin shapes.
    public static class DrawerFactory
    {
        private static readonly Dictionary<Type, IShapeDrawer> _drawers = new Dictionary<Type, IShapeDrawer>();

        static DrawerFactory()
        {
            // Register the "shape type -> painter" correspondence
            RegisterDrawer<Line>(new LineDrawer());
            RegisterDrawer<RectangleShape>(new RectangleDrawer());
            RegisterDrawer<Square>(new RectangleDrawer());
            RegisterDrawer<Ellipse>(new EllipseDrawer());
            RegisterDrawer<Circle>(new EllipseDrawer());
            RegisterDrawer<Triangle>(new TriangleDrawer());
        }

        /// Registers a drawer for a specific shape type.
        public static void RegisterDrawer<T>(IShapeDrawer drawer) where T : Shape
        {
            _drawers[typeof(T)] = drawer;
        }

        /// Registers a drawer for a shape type (non-generic version for plugins).
        public static void RegisterDrawer(Type shapeType, IShapeDrawer drawer)
        {
            if (!typeof(Shape).IsAssignableFrom(shapeType))
            {
                throw new ArgumentException($"Type {shapeType.Name} must inherit from Shape");
            }
            _drawers[shapeType] = drawer;
        }

        /// Gets a drawer for the given shape.
        public static IShapeDrawer GetDrawer(Shape shape)
        {
            if (_drawers.TryGetValue(shape.GetType(), out var drawer))
                return drawer;

            throw new ArgumentException($"Нет рисовальщика для типа: {shape.GetType().Name}");
        }
    }
}