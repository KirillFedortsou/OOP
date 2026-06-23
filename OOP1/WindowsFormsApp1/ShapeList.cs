using System.Collections.Generic;
using System.Drawing;

namespace OOP_Shapes
{
    public class ShapeList
    {
        private List<Shape> _shapes = new List<Shape>();

        public void AddShape(Shape shape)
        {
            _shapes.Add(shape);
        }

        public void DrawAll(Graphics g)
        {
            foreach (Shape shape in _shapes)
            {
                shape.Draw(g);
            }
        }

        public List<string> GetAllDescriptions()
        {
            List<string> descriptions = new List<string>();
            foreach (Shape shape in _shapes)
            {
                descriptions.Add(shape.ToString());
            }
            return descriptions;
        }
    }
}