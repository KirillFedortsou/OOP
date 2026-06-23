using OOP3;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;
using System.Xml.Linq;

namespace OOP3
{
    // Interface for serialization strategy
    public interface IShapeSerializer
    {
        XElement Serialize(Shape shape);
        Shape Deserialize(XElement element);
    }

    // Base serializer with common functionality
    public abstract class ShapeSerializerBase : IShapeSerializer
    {
        // Serializes common properties shared by all shapes
        protected XElement SerializeBase(Shape shape, string typeName)
        {
            return new XElement(typeName,
                new XElement("X", shape.GetX()),
                new XElement("Y", shape.GetY()),
                new XElement("Width", shape.GetWidth()),
                new XElement("Height", shape.GetHeight()),
                new XElement("Color",
                    new XAttribute("A", shape.GetColor().A),
                    new XAttribute("R", shape.GetColor().R),
                    new XAttribute("G", shape.GetColor().G),
                    new XAttribute("B", shape.GetColor().B)
                )
            );
        }

        // Deserializes common properties from XML
        protected void DeserializeBase(XElement element, out int x, out int y,
            out int width, out int height, out Color color)
        {
            x = int.Parse(element.Element("X").Value);
            y = int.Parse(element.Element("Y").Value);
            width = int.Parse(element.Element("Width").Value);
            height = int.Parse(element.Element("Height").Value);

            var colorElement = element.Element("Color");
            int a = int.Parse(colorElement.Attribute("A").Value);
            int r = int.Parse(colorElement.Attribute("R").Value);
            int g = int.Parse(colorElement.Attribute("G").Value);
            int b = int.Parse(colorElement.Attribute("B").Value);
            color = Color.FromArgb(a, r, g, b);
        }

        public abstract XElement Serialize(Shape shape);
        public abstract Shape Deserialize(XElement element);
    }

    // Serializer for Line
    public class LineSerializer : ShapeSerializerBase
    {
        public override XElement Serialize(Shape shape)
        {
            if (!(shape is Line line))
                throw new ArgumentException("Shape must be a Line");

            var element = new XElement("Line",
                new XElement("X1", line.GetX1()),
                new XElement("Y1", line.GetY1()),
                new XElement("X2", line.GetX2()),
                new XElement("Y2", line.GetY2()),
                new XElement("Color",
                    new XAttribute("A", line.GetColor().A),
                    new XAttribute("R", line.GetColor().R),
                    new XAttribute("G", line.GetColor().G),
                    new XAttribute("B", line.GetColor().B)
                )
            );
            return element;
        }

        public override Shape Deserialize(XElement element)
        {
            int x1 = int.Parse(element.Element("X1").Value);
            int y1 = int.Parse(element.Element("Y1").Value);
            int x2 = int.Parse(element.Element("X2").Value);
            int y2 = int.Parse(element.Element("Y2").Value);

            var colorElement = element.Element("Color");
            Color color = Color.FromArgb(
                int.Parse(colorElement.Attribute("A").Value),
                int.Parse(colorElement.Attribute("R").Value),
                int.Parse(colorElement.Attribute("G").Value),
                int.Parse(colorElement.Attribute("B").Value)
            );

            return new Line(x1, y1, x2, y2, color);
        }
    }

    // Serializer for Rectangle
    public class RectangleSerializer : ShapeSerializerBase
    {
        public override XElement Serialize(Shape shape)
        {
            return SerializeBase(shape, "Rectangle");
        }

        public override Shape Deserialize(XElement element)
        {
            DeserializeBase(element, out int x, out int y, out int width,
                out int height, out Color color);
            return new RectangleShape(x, y, width, height, color);
        }
    }

    // Serializer for Square
    public class SquareSerializer : ShapeSerializerBase
    {
        public override XElement Serialize(Shape shape)
        {
            return SerializeBase(shape, "Square");
        }

        public override Shape Deserialize(XElement element)
        {
            DeserializeBase(element, out int x, out int y, out int width,
                out int height, out Color color);
            return new Square(x, y, width, color);
        }
    }

    // Serializer for Ellipse
    public class EllipseSerializer : ShapeSerializerBase
    {
        public override XElement Serialize(Shape shape)
        {
            return SerializeBase(shape, "Ellipse");
        }

        public override Shape Deserialize(XElement element)
        {
            DeserializeBase(element, out int x, out int y, out int width,
                out int height, out Color color);
            return new Ellipse(x, y, width, height, color);
        }
    }

    // Serializer for Circle
    public class CircleSerializer : ShapeSerializerBase
    {
        public override XElement Serialize(Shape shape)
        {
            return SerializeBase(shape, "Circle");
        }

        public override Shape Deserialize(XElement element)
        {
            DeserializeBase(element, out int x, out int y, out int width,
                out int height, out Color color);
            return new Circle(x, y, width / 2, color);
        }
    }

    // Serializer for Triangle
    public class TriangleSerializer : ShapeSerializerBase
    {
        public override XElement Serialize(Shape shape)
        {
            if (!(shape is Triangle triangle))
                throw new ArgumentException("Shape must be a Triangle");

            var element = SerializeBase(shape, "Triangle");

            var points = triangle.GetPoints();
            var pointsElement = new XElement("Points");
            foreach (var point in points)
            {
                pointsElement.Add(new XElement("Point",
                    new XAttribute("X", point.X),
                    new XAttribute("Y", point.Y)
                ));
            }
            element.Add(pointsElement);

            return element;
        }

        public override Shape Deserialize(XElement element)
        {
            DeserializeBase(element, out int x, out int y, out int width,
                out int height, out Color color);
            return new Triangle(x, y, width, color);
        }
    }

    // Factory for managing serializers
    public static class SerializerFactory
    {
        private static readonly Dictionary<Type, IShapeSerializer> _serializers =
            new Dictionary<Type, IShapeSerializer>();

        private static readonly Dictionary<string, IShapeSerializer> _deserializers =
            new Dictionary<string, IShapeSerializer>();

        static SerializerFactory()
        {
            // Register serializers for each shape type
            RegisterSerializer<Line>("Line", new LineSerializer());
            RegisterSerializer<RectangleShape>("Rectangle", new RectangleSerializer());
            RegisterSerializer<Square>("Square", new SquareSerializer());
            RegisterSerializer<Ellipse>("Ellipse", new EllipseSerializer());
            RegisterSerializer<Circle>("Circle", new CircleSerializer());
            RegisterSerializer<Triangle>("Triangle", new TriangleSerializer());
        }

        // Registers a serializer for a specific shape type
        public static void RegisterSerializer<T>(string xmlTypeName, IShapeSerializer serializer)
            where T : Shape
        {
            _serializers[typeof(T)] = serializer;
            _deserializers[xmlTypeName] = serializer;
        }

        // Gets the appropriate serializer for a shape instance
        public static IShapeSerializer GetSerializer(Shape shape)
        {
            if (_serializers.TryGetValue(shape.GetType(), out var serializer))
                return serializer;

            throw new ArgumentException($"No serializer found for type: {shape.GetType().Name}");
        }

        // Gets the appropriate deserializer based on XML element name
        public static IShapeSerializer GetDeserializer(string xmlTypeName)
        {
            if (_deserializers.TryGetValue(xmlTypeName, out var serializer))
                return serializer;

            throw new ArgumentException($"No deserializer found for XML type: {xmlTypeName}");
        }
    }

    // Main XML serialization manager
    public class XmlShapeSerializer
    {
        // Serializes a list of shapes to an XML file
        public void SerializeToFile(List<Shape> shapes, string filePath)
        {
            var root = new XElement("Shapes");

            foreach (var shape in shapes)
            {
                var serializer = SerializerFactory.GetSerializer(shape);
                var shapeElement = serializer.Serialize(shape);
                root.Add(shapeElement);
            }

            var document = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                root
            );

            document.Save(filePath);
        }

        // Deserializes shapes from an XML file
        public List<Shape> DeserializeFromFile(string filePath)
        {
            var shapes = new List<Shape>();
            var document = XDocument.Load(filePath);
            var root = document.Element("Shapes");

            if (root == null)
                throw new InvalidOperationException("Invalid XML format: missing root element 'Shapes'");

            foreach (var element in root.Elements())
            {
                var deserializer = SerializerFactory.GetDeserializer(element.Name.LocalName);
                var shape = deserializer.Deserialize(element);
                shapes.Add(shape);
            }

            return shapes;
        }
    }
}