using System.Collections.Generic;
using System.Drawing;

namespace FiguresLibrary
{
    /// <summary>
    /// Класс для хранения списка фигур и управления ими.
    /// </summary>
    public class ShapeList
    {
        private List<Shape> _shapes = new List<Shape>();

        /// <summary>
        /// Добавить фигуру в список.
        /// </summary>
        public void AddShape(Shape shape)
        {
            _shapes.Add(shape);
        }

        /// <summary>
        /// Отрисовать все фигуры на заданной графической поверхности.
        /// </summary>
        public void DrawAll(Graphics g)
        {
            foreach (var shape in _shapes)
            {
                shape.Draw(g);
            }
        }

        /// <summary>
        /// Получить текстовое описание всех фигур.
        /// </summary>
        public List<string> GetAllDescriptions()
        {
            List<string> descriptions = new List<string>();
            foreach (var shape in _shapes)
            {
                descriptions.Add(shape.ToString());
            }
            return descriptions;
        }
    }
}