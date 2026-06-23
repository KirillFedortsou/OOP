using System;
using OOP5;
using OOP5.PluginCore;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;

namespace JsonProcessorPlugin
{
    /// <summary>
    /// Plugin for processing shape data in JSON format
    /// </summary>
    public class JsonProcessor : IDataProcessorPlugin
    {
        public string ProcessorName => "JSON Processor";
        public string Description => "Сохраняет и загружает фигуры в формате JSON";
        public string FileExtension => ".json";

        public bool CanProcess(string filePath)
        {
            return Path.GetExtension(filePath).Equals(FileExtension, StringComparison.OrdinalIgnoreCase);
        }

        public string ProcessBeforeSave(List<Shape> shapes)
        {
            var shapeDataList = new List<ShapeData>();

            foreach (Shape shape in shapes)
            {
                var shapeData = new ShapeData
                {
                    Type = shape.GetName(),
                    X = shape.GetX(),
                    Y = shape.GetY(),
                    Width = shape.GetWidth(),
                    Height = shape.GetHeight(),
                    ColorArgb = shape.GetColor().ToArgb()
                };

                // Special handling for Line
                if (shape is Line line)
                {
                    shapeData.X2 = line.GetX2();
                    shapeData.Y2 = line.GetY2();
                }

                // Special handling for Triangle
                if (shape is Triangle triangle)
                {
                    var points = triangle.GetPoints();
                    shapeData.Points = new List<PointData>();
                    foreach (var point in points)
                    {
                        shapeData.Points.Add(new PointData { X = point.X, Y = point.Y });
                    }
                }

                // Special handling for Pentagon
                if (shape.GetName() == "Pentagon")
                {
                    var pentagonType = shape.GetType();
                    var getPointsMethod = pentagonType.GetMethod("GetPoints");
                    if (getPointsMethod != null)
                    {
                        var points = (System.Drawing.Point[])getPointsMethod.Invoke(shape, null);
                        shapeData.Points = new List<PointData>();
                        foreach (var point in points)
                        {
                            shapeData.Points.Add(new PointData { X = point.X, Y = point.Y });
                        }
                    }
                }

                shapeDataList.Add(shapeData);
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return JsonSerializer.Serialize(new { Shapes = shapeDataList, Count = shapeDataList.Count }, options);
        }

        public List<Shape> ProcessAfterLoad(string data)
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
                    try
                    {
                        string type = shapeElement.GetProperty("type").GetString();
                        int x = shapeElement.GetProperty("x").GetInt32();
                        int y = shapeElement.GetProperty("y").GetInt32();
                        int width = shapeElement.GetProperty("width").GetInt32();
                        int height = shapeElement.GetProperty("height").GetInt32();
                        Color color = Color.FromArgb(shapeElement.GetProperty("colorArgb").GetInt32());

                        Shape shape = null;

                        switch (type)
                        {
                            case "Line":
                                int x2 = shapeElement.GetProperty("x2").GetInt32();
                                int y2 = shapeElement.GetProperty("y2").GetInt32();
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
                        System.Diagnostics.Debug.WriteLine($"Error loading shape: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка парсинга JSON: {ex.Message}");
            }

            return shapes;
        }

        // Helper classes for JSON serialization
        private class ShapeData
        {
            public string Type { get; set; }
            public int X { get; set; }
            public int Y { get; set; }
            public int Width { get; set; }
            public int Height { get; set; }
            public int ColorArgb { get; set; }
            public int? X2 { get; set; }
            public int? Y2 { get; set; }
            public List<PointData> Points { get; set; }
        }

        private class PointData
        {
            public int X { get; set; }
            public int Y { get; set; }
        }
    }
}