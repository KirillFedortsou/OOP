using OOP5.PluginCore;
using OOP5;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;

namespace XmlJsonTransformerPlugin
{
    /// Plugin for transforming between XML and JSON formats
    public class XmlJsonTransformer : IDataProcessorPlugin
    {
        // Static field to store last chosen format
        private static bool _lastChosenFormatWasJson = false;

        public string ProcessorName => "XML ↔ JSON Transformer";
        public string Description => "Автоматически определяет формат входного файла и сохраняет в выбранном формате (XML или JSON)";
        public string FileExtension => ".xml";

        public bool CanProcess(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();
            return ext == ".xml" || ext == ".json";
        }

        public string ProcessBeforeSave(List<Shape> shapes)
        {
            // Ask user which format to use for saving
            var result = System.Windows.Forms.MessageBox.Show(
                "Выберите формат для сохранения:\n\nДА - JSON формат\nНЕТ - XML формат",
                "Выбор формата",
                System.Windows.Forms.MessageBoxButtons.YesNoCancel,
                System.Windows.Forms.MessageBoxIcon.Question);

            if (result == System.Windows.Forms.DialogResult.Cancel)
            {
                throw new OperationCanceledException("Сохранение отменено пользователем");
            }

            bool useJson = result == System.Windows.Forms.DialogResult.Yes;
            _lastChosenFormatWasJson = useJson;

            if (useJson)
            {
                return ConvertToJson(shapes);
            }
            else
            {
                return ConvertToXml(shapes);
            }
        }

        public List<Shape> ProcessAfterLoad(string data)
        {
            // Auto-detect format
            data = data.TrimStart();

            if (data.StartsWith("<"))
            {
                System.Windows.Forms.MessageBox.Show(
                    "Обнаружен XML формат.\nДанные будут загружены из XML.",
                    "Формат данных",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information);
                return LoadFromXml(data);
            }
            else if (data.StartsWith("{") || data.StartsWith("["))
            {
                System.Windows.Forms.MessageBox.Show(
                    "Обнаружен JSON формат.\nДанные будут загружены из JSON.",
                    "Формат данных",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information);
                return LoadFromJson(data);
            }
            else
            {
                throw new Exception("Неизвестный формат данных. Поддерживаются только XML и JSON.");
            }
        }

        private string ConvertToXml(List<Shape> shapes)
        {
            XDocument doc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("Shapes",
                    new XAttribute("Count", shapes.Count),
                    new XAttribute("Format", "XML"),
                    new XAttribute("Version", "1.0"),
                    new XAttribute("Generator", "XmlJsonTransformer")
                )
            );

            XElement root = doc.Root;

            foreach (Shape shape in shapes)
            {
                XElement shapeElement = CreateXmlShapeElement(shape);
                root.Add(shapeElement);
            }

            return doc.ToString();
        }

        private XElement CreateXmlShapeElement(Shape shape)
        {
            XElement shapeElement = new XElement("Shape",
                new XAttribute("Type", shape.GetName()),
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

            if (shape is Line line)
            {
                shapeElement.Add(
                    new XElement("X2", line.GetX2()),
                    new XElement("Y2", line.GetY2())
                );
            }

            return shapeElement;
        }

        private string ConvertToJson(List<Shape> shapes)
        {
            var shapeDataList = shapes.Select(shape => new
            {
                type = shape.GetName(),
                x = shape.GetX(),
                y = shape.GetY(),
                width = shape.GetWidth(),
                height = shape.GetHeight(),
                color = new
                {
                    a = shape.GetColor().A,
                    r = shape.GetColor().R,
                    g = shape.GetColor().G,
                    b = shape.GetColor().B
                },
                x2 = shape is Line line ? (int?)line.GetX2() : null,
                y2 = shape is Line l ? (int?)l.GetY2() : null
            }).ToList();

            var result = new
            {
                format = "JSON",
                version = "1.0",
                generator = "XmlJsonTransformer",
                count = shapes.Count,
                shapes = shapeDataList
            };

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return JsonSerializer.Serialize(result, options);
        }

        private List<Shape> LoadFromXml(string data)
        {
            List<Shape> shapes = new List<Shape>();
            XDocument doc = XDocument.Parse(data);

            foreach (XElement shapeElement in doc.Root.Elements("Shape"))
            {
                Shape shape = ParseXmlShape(shapeElement);
                if (shape != null)
                {
                    shapes.Add(shape);
                }
            }

            return shapes;
        }

        private Shape ParseXmlShape(XElement shapeElement)
        {
            try
            {
                string type = shapeElement.Attribute("Type").Value;
                int x = int.Parse(shapeElement.Element("X").Value);
                int y = int.Parse(shapeElement.Element("Y").Value);
                int width = int.Parse(shapeElement.Element("Width").Value);
                int height = int.Parse(shapeElement.Element("Height").Value);

                Color color;
                var colorElement = shapeElement.Element("Color");
                if (colorElement != null && colorElement.HasAttributes)
                {
                    int a = int.Parse(colorElement.Attribute("A").Value);
                    int r = int.Parse(colorElement.Attribute("R").Value);
                    int g = int.Parse(colorElement.Attribute("G").Value);
                    int b = int.Parse(colorElement.Attribute("B").Value);
                    color = Color.FromArgb(a, r, g, b);
                }
                else
                {
                    color = Color.Black;
                }

                return CreateShapeByType(type, x, y, width, height, color, shapeElement);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error parsing XML shape: {ex.Message}");
                return null;
            }
        }

        private List<Shape> LoadFromJson(string data)
        {
            List<Shape> shapes = new List<Shape>();

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var jsonData = JsonSerializer.Deserialize<JsonDocument>(data, options);
                var shapesArray = jsonData.RootElement.GetProperty("shapes");

                foreach (var shapeElement in shapesArray.EnumerateArray())
                {
                    Shape shape = ParseJsonShape(shapeElement);
                    if (shape != null)
                    {
                        shapes.Add(shape);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка парсинга JSON: {ex.Message}");
            }

            return shapes;
        }

        private Shape ParseJsonShape(JsonElement shapeElement)
        {
            try
            {
                string type = shapeElement.GetProperty("type").GetString();
                int x = shapeElement.GetProperty("x").GetInt32();
                int y = shapeElement.GetProperty("y").GetInt32();
                int width = shapeElement.GetProperty("width").GetInt32();
                int height = shapeElement.GetProperty("height").GetInt32();

                Color color = Color.Black;
                if (shapeElement.TryGetProperty("color", out var colorElement))
                {
                    int a = colorElement.GetProperty("a").GetInt32();
                    int r = colorElement.GetProperty("r").GetInt32();
                    int g = colorElement.GetProperty("g").GetInt32();
                    int b = colorElement.GetProperty("b").GetInt32();
                    color = Color.FromArgb(a, r, g, b);
                }

                return CreateShapeByType(type, x, y, width, height, color, shapeElement);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error parsing JSON shape: {ex.Message}");
                return null;
            }
        }

        private Shape CreateShapeByType(string type, int x, int y, int width, int height, Color color, object extraData)
        {
            try
            {
                switch (type)
                {
                    case "Line":
                        int x2 = 0, y2 = 0;
                        if (extraData is XElement xElem)
                        {
                            x2 = int.Parse(xElem.Element("X2")?.Value ?? "0");
                            y2 = int.Parse(xElem.Element("Y2")?.Value ?? "0");
                        }
                        else if (extraData is JsonElement jElem)
                        {
                            x2 = jElem.TryGetProperty("x2", out var x2Prop) ? x2Prop.GetInt32() : x + width;
                            y2 = jElem.TryGetProperty("y2", out var y2Prop) ? y2Prop.GetInt32() : y + height;
                        }
                        return new Line(x, y, x2, y2, color);

                    case "Rectangle":
                        return new RectangleShape(x, y, width, height, color);

                    case "Square":
                        return new Square(x, y, width, color);

                    case "Ellipse":
                        return new Ellipse(x, y, width, height, color);

                    case "Circle":
                        int radius = width / 2;
                        return new Circle(x + radius, y + radius, radius, color);

                    case "Triangle":
                        return new Triangle(x, y, width, color);

                    case "Pentagon":
                        try
                        {
                            int centerX = x + width / 2;
                            int centerY = y + height / 2;
                            int pentRadius = width / 2;
                            return ShapeFactory.CreateShape("Пятиугольник", new[] { centerX, centerY, pentRadius });
                        }
                        catch
                        {
                            return null;
                        }

                    default:
                        System.Diagnostics.Debug.WriteLine($"Unknown shape type: {type}");
                        return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating shape: {ex.Message}");
                return null;
            }
        }
    }
}