using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using OOP6.PluginCore;
using OOP6;

namespace ChecksumProcessorPlugin
{
    /// Plugin for processing shape data with checksum validation
    public class ChecksumProcessor : IDataProcessorPlugin
    {
        public string ProcessorName => "Checksum Validator";
        public string Description => "Сохраняет фигуры в текстовом формате с контрольной суммой MD5";
        public string FileExtension => ".chk";

        public bool CanProcess(string filePath)
        {
            return Path.GetExtension(filePath).Equals(FileExtension, StringComparison.OrdinalIgnoreCase);
        }

        public string ProcessBeforeSave(List<Shape> shapes)
        {
            StringBuilder sb = new StringBuilder();

            // Header
            sb.AppendLine("SHAPES_WITH_CHECKSUM_V1.0");
            sb.AppendLine($"COUNT={shapes.Count}");
            sb.AppendLine($"TIMESTAMP={DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine("---DATA---");

            // Shapes data
            foreach (Shape shape in shapes)
            {
                string shapeData = SerializeShape(shape);
                sb.AppendLine(shapeData);
            }

            string data = sb.ToString();

            // Calculate checksum
            string checksum = CalculateMD5(data);

            // Add checksum at the end
            sb.AppendLine("---CHECKSUM---");
            sb.AppendLine(checksum);

            return sb.ToString();
        }

        public List<Shape> ProcessAfterLoad(string data)
        {
            List<Shape> shapes = new List<Shape>();

            try
            {
                string[] lines = data.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                // Find checksum
                int checksumIndex = Array.FindIndex(lines, l => l == "---CHECKSUM---");
                if (checksumIndex == -1 || checksumIndex >= lines.Length - 1)
                {
                    throw new Exception("Контрольная сумма не найдена!");
                }

                string storedChecksum = lines[checksumIndex + 1];

                // Extract data without checksum
                StringBuilder dataBuilder = new StringBuilder();
                for (int i = 0; i < checksumIndex; i++)
                {
                    dataBuilder.AppendLine(lines[i]);
                }

                string dataWithoutChecksum = dataBuilder.ToString();
                string calculatedChecksum = CalculateMD5(dataWithoutChecksum);

                // Validate checksum
                if (!storedChecksum.Equals(calculatedChecksum, StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception($"Контрольная сумма не совпадает!\nОжидалось: {storedChecksum}\nПолучено: {calculatedChecksum}\n\nФайл мог быть поврежден!");
                }

                // Parse shapes
                int dataStart = Array.FindIndex(lines, l => l == "---DATA---");
                if (dataStart == -1)
                {
                    throw new Exception("Данные фигур не найдены!");
                }

                for (int i = dataStart + 1; i < checksumIndex; i++)
                {
                    try
                    {
                        Shape shape = DeserializeShape(lines[i]);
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
                throw new Exception($"Ошибка загрузки файла с контрольной суммой: {ex.Message}");
            }

            return shapes;
        }

        private string SerializeShape(Shape shape)
        {
            string type = shape.GetName();
            int x = shape.GetX();
            int y = shape.GetY();
            int width = shape.GetWidth();
            int height = shape.GetHeight();
            int colorArgb = shape.GetColor().ToArgb();

            string baseData = $"{type}|{x}|{y}|{width}|{height}|{colorArgb}";

            // Special handling for Line
            if (shape is Line line)
            {
                baseData += $"|{line.GetX2()}|{line.GetY2()}";
            }

            // Special handling for Triangle
            if (shape is Triangle triangle)
            {
                var points = triangle.GetPoints();
                baseData += $"|POINTS:{points.Length}";
                foreach (var point in points)
                {
                    baseData += $"|{point.X},{point.Y}";
                }
            }

            // Special handling for Pentagon (from plugin)
            if (shape.GetName() == "Pentagon")
            {
                var pentagonType = shape.GetType();
                var getPointsMethod = pentagonType.GetMethod("GetPoints");
                if (getPointsMethod != null)
                {
                    var points = (System.Drawing.Point[])getPointsMethod.Invoke(shape, null);
                    baseData += $"|POINTS:{points.Length}";
                    foreach (var point in points)
                    {
                        baseData += $"|{point.X},{point.Y}";
                    }
                }
            }

            return baseData;
        }

        private Shape DeserializeShape(string data)
        {
            string[] parts = data.Split('|');
            if (parts.Length < 6) return null;

            string type = parts[0];
            int x = int.Parse(parts[1]);
            int y = int.Parse(parts[2]);
            int width = int.Parse(parts[3]);
            int height = int.Parse(parts[4]);
            Color color = Color.FromArgb(int.Parse(parts[5]));

            Shape shape = null;

            switch (type)
            {
                case "Line":
                    if (parts.Length >= 8)
                    {
                        int x2 = int.Parse(parts[6]);
                        int y2 = int.Parse(parts[7]);
                        shape = new Line(x, y, x2, y2, color);
                    }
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

            return shape;
        }

        private string CalculateMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }
    }
}