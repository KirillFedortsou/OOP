using OOP5;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace OOP5
{
    public class ShapeList
    {
        private List<Shape> _shapes = new List<Shape>();

        public int Count => _shapes.Count;

        public void AddShape(Shape shape)
        {
            _shapes.Add(shape);
        }

        public void Clear()
        {
            _shapes.Clear();
        }

        public void DrawAll(Graphics g)
        {
            foreach (Shape shape in _shapes)
            {
                IShapeDrawer drawer = DrawerFactory.GetDrawer(shape);
                drawer.Draw(g, shape);
            }
        }

        public List<string> GetAllDescriptions()
        {
            return _shapes.Select(s => s.ToString()).ToList();
        }

        // Method to get all shapes
        public List<Shape> GetAllShapes()
        {
            return new List<Shape>(_shapes);
        }

        // Set shapes (for loading)
        public void SetShapes(List<Shape> shapes)
        {
            _shapes = new List<Shape>(shapes);
        }
    }
}