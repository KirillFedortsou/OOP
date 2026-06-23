using OOP3;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace OOP3
{
    // Manages a collection of shapes with serialization support
    public class ShapeList
    {
        private List<Shape> _shapes = new List<Shape>();
        private XmlShapeSerializer _serializer = new XmlShapeSerializer();

        public int Count => _shapes.Count;

        // Adds a shape to the collection
        public void AddShape(Shape shape)
        {
            _shapes.Add(shape);
        }

        // Removes a shape at the specified index
        public void RemoveAt(int index)
        {
            if (index >= 0 && index < _shapes.Count)
            {
                _shapes.RemoveAt(index);
            }
        }

        // Gets a shape at the specified index
        public Shape GetShape(int index)
        {
            if (index >= 0 && index < _shapes.Count)
            {
                return _shapes[index];
            }
            return null;
        }

        // Updates a shape at the specified index
        public void UpdateShape(int index, Shape newShape)
        {
            if (index >= 0 && index < _shapes.Count)
            {
                _shapes[index] = newShape;
            }
        }

        // Clears all shapes from the collection
        public void Clear()
        {
            _shapes.Clear();
        }

        // Draws all shapes using their respective drawers
        public void DrawAll(Graphics g)
        {
            foreach (Shape shape in _shapes)
            {
                IShapeDrawer drawer = DrawerFactory.GetDrawer(shape);
                drawer.Draw(g, shape);
            }
        }

        // Returns string descriptions of all shapes
        public List<string> GetAllDescriptions()
        {
            return _shapes.Select(s => s.ToString()).ToList();
        }

        // Serializes all shapes to an XML file
        public void SaveToXml(string filePath)
        {
            _serializer.SerializeToFile(_shapes, filePath);
        }

        // Deserializes shapes from an XML file
        public void LoadFromXml(string filePath)
        {
            _shapes = _serializer.DeserializeFromFile(filePath);
        }

        // Gets all shapes as a list
        public List<Shape> GetAllShapes()
        {
            return new List<Shape>(_shapes);
        }
    }
}