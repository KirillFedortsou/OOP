using OOP5.PluginCore;
using OOP5;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Xml.Linq;

namespace XmlProcessorPlugin
{
    /// Plugin for processing shape data in XML format
    public class XmlProcessor : IDataProcessorPlugin
    {
        public string ProcessorName => "XML Processor";
        public string Description => "Сохраняет и загружает фигуры в формате XML";
        public string FileExtension => ".xml";

        public bool CanProcess(string filePath)
        {
            return Path.GetExtension(filePath).Equals(FileExtension, StringComparison.OrdinalIgnoreCase);
        }

        public string ProcessBeforeSave(List<Shape> shapes)
        {
            XDocument doc = new XDocument(
                new XElement("Shapes",
                    new XAttribute("Count", shapes.Count)
                )
            );

            XElement root = doc.Root;

            foreach (Shape shape in shapes)
            {
                XElement shapeElement = new XElement("Shape",
                    new XAttribute("Type", shape.GetName()),
                    new XElement("X", shape.GetX()),
                    new XElement("Y", shape.GetY()),
                    new XElement("Width", shape.GetWidth()),
                    new XElement("Height", shape.GetHeight()),
                    new XElement("Color", shape.GetColor().ToArgb())
                );

                // Special handling for Line
                if (shape is Line line)
                {
                    shapeElement.Add(new XElement("X2", line.GetX2()));
                    shapeElement.Add(new XElement("Y2", line.GetY2()));
                }

                // Special handling for Triangle
                if (shape is Triangle triangle)
                {
                    XElement pointsElement = new XElement("Points");
                    foreach (var point in triangle.GetPoints())
                    {
                        pointsElement.Add(new XElement("Point",
                            new XAttribute("X", point.X),
                            new XAttribute("Y", point.Y)
                        ));
                    }
                    shapeElement.Add(pointsElement);
                }

                // Special handling for Pentagon (plugin shape)
                if (shape.GetName() == "Pentagon")
                {
                    var pentagonType = shape.GetType();
                    var getPointsMethod = pentagonType.GetMethod("GetPoints");
                    if (getPointsMethod != null)
                    {
                        var points = (System.Drawing.Point[])getPointsMethod.Invoke(shape, null);
                        XElement pointsElement = new XElement("Points");
                        foreach (var point in points)
                        {
                            pointsElement.Add(new XElement("Point",
                                new XAttribute("X", point.X),
                                new XAttribute("Y", point.Y)
                            ));
                        }
                        shapeElement.Add(pointsElement);
                    }
                }

                root.Add(shapeElement);
            }

            return doc.ToString();
        }

        public List<Shape> ProcessAfterLoad(string data)
        {
            List<Shape> shapes = new List<Shape>();
            XDocument doc = XDocument.Parse(data);

            foreach (XElement shapeElement in doc.Root.Elements("Shape"))
            {
                try
                {
                    string type = shapeElement.Attribute("Type").Value;
                    int x = int.Parse(shapeElement.Element("X").Value);
                    int y = int.Parse(shapeElement.Element("Y").Value);
                    int width = int.Parse(shapeElement.Element("Width").Value);
                    int height = int.Parse(shapeElement.Element("Height").Value);
                    Color color = Color.FromArgb(int.Parse(shapeElement.Element("Color").Value));

                    Shape shape = null;

                    switch (type)
                    {
                        case "Line":
                            int x2 = int.Parse(shapeElement.Element("X2").Value);
                            int y2 = int.Parse(shapeElement.Element("Y2").Value);
                            shape = new Line(x, y, x2, y2, color);
                            break;

                        case "Rectangle":
                            shape = new RectangleShape(x, y, width, height, color);
                            break;

                        case "Square":
                            shape = new Square(x, y, width, color);
                            break;

                        case "Ellipse":
                            shape = new Ellipse(x, y, width, height, color);
                            break;

                        case "Circle":
                            int radius = width / 2;
                            shape = new Circle(x + radius, y + radius, radius, color);
                            break;

                        case "Triangle":
                            shape = new Triangle(x, y, width, color);
                            break;

                        case "Pentagon":
                            // Try to create pentagon using factory
                            int centerX = x + width / 2;
                            int centerY = y + height / 2;
                            int pentRadius = width / 2;
                            shape = ShapeFactory.CreateShape("Пятиугольник", new[] { centerX, centerY, pentRadius });
                            break;
                    }

                    if (shape != null)
                    {
                        shapes.Add(shape);
                    }
                }
                catch (Exception ex)
                {
                    // Skip invalid shapes
                    System.Diagnostics.Debug.WriteLine($"Error loading shape: {ex.Message}");
                }
            }

            return shapes;
        }
    }
}