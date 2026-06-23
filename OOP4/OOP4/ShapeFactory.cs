using OOP4;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace OOP4
{
    // A factory for creating shape objects based on a string key.
    // Adding a new shape type does not require changing this class,
    // simply register a new constructor via RegisterShape.
    public static class ShapeFactory
    {
        // Dictionary mapping a shape type name to a constructor function.
        // The function takes an array of parameters and returns a Shape.
        private static readonly Dictionary<string, Func<int[], Shape>> _creators =
            new Dictionary<string, Func<int[], Shape>>();

        // Static constructor to register all available shape types.
        static ShapeFactory()
        {
            // Register constructors for each shape type.
            // Each lambda accepts an array of parameters and creates the corresponding shape.
            RegisterShape("Линия", p => new Line(p[0], p[1], p[2], p[3], Color.Black));
            RegisterShape("Прямоугольник", p => new RectangleShape(p[0], p[1], p[2], p[3], Color.Black));
            RegisterShape("Квадрат", p => new Square(p[0], p[1], p[2], Color.Black));
            RegisterShape("Эллипс", p => new Ellipse(p[0], p[1], p[2], p[3], Color.Black));
            RegisterShape("Круг", p => new Circle(p[0], p[1], p[2], Color.Black));
            RegisterShape("Треугольник", p => new Triangle(p[0], p[1], p[2], Color.Black));
        }

        // Method for registering a new shape.
        // typeName is the key the user will select.
        // creator is a function that creates a Shape from an array of integers (parameters).
        public static void RegisterShape(string typeName, Func<int[], Shape> creator)
        {
            _creators[typeName] = creator;
        }

        // Returns a list of all registered shape names.
        public static IEnumerable<string> GetAvailableShapes()
        {
            return _creators.Keys;
        }

        // Creates a shape by its type name and parameters.
        // Throws an exception if the name is not found.
        public static Shape CreateShape(string typeName, int[] parameters)
        {
            if (_creators.TryGetValue(typeName, out var creator))
            {
                return creator(parameters);
            }

            throw new ArgumentException($"Неизвестный тип фигуры: {typeName}");
        }
    }
}