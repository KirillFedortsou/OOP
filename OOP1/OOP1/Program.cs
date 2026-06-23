using System;
using System.Drawing;
using System.Windows.Forms; // Для формы и PictureBox
using FiguresLibrary;
using static System.Net.Mime.MediaTypeNames;

namespace OOP_Shapes_Demo
{
    // Создаем простую форму для отображения графики
    public class MainForm : Form
    {
        private ShapeList _shapeList;
        private Button _drawButton;
        private ListBox _textOutputBox;

        public MainForm()
        {
            this.Text = "OOP Shapes Demo";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Инициализация списка фигур (статическая инициализация)
            _shapeList = new ShapeList();
            InitializeShapes();

            // Создаем PictureBox для рисования
            PictureBox pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Кнопка для запуска рисования
            _drawButton = new Button
            {
                Text = "Draw Shapes",
                Location = new Point(10, 10),
                Size = new Size(100, 30)
            };
            _drawButton.Click += (sender, args) => pictureBox.Invalidate(); // Перерисовать

            // ListBox для текстового вывода
            _textOutputBox = new ListBox
            {
                Location = new Point(650, 10),
                Size = new Size(130, 200)
            };
            foreach (string desc in _shapeList.GetAllDescriptions())
            {
                _textOutputBox.Items.Add(desc);
            }

            // Добавляем элементы на форму
            pictureBox.Paint += PictureBox_Paint;
            this.Controls.Add(pictureBox);
            pictureBox.Controls.Add(_drawButton);
            pictureBox.Controls.Add(_textOutputBox);
        }

        /// <summary>
        /// Статическая инициализация списка фигур.
        /// </summary>
        private void InitializeShapes()
        {
            _shapeList.AddShape(new Line(50, 50, 150, 150, Color.Black));
            _shapeList.AddShape(new RectangleShape(200, 50, 100, 80, Color.Red));
            _shapeList.AddShape(new Square(350, 50, 80, Color.Blue));
            _shapeList.AddShape(new Ellipse(50, 200, 120, 60, Color.Green));
            _shapeList.AddShape(new Circle(250, 220, 40, Color.Orange));
            _shapeList.AddShape(new Triangle(400, 200, 100, Color.Purple));
        }

        /// <summary>
        /// Обработчик события рисования на PictureBox.
        /// </summary>
        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            // Очищаем фон
            e.Graphics.Clear(Color.White);
            // Рисуем все фигуры из списка
            _shapeList.DrawAll(e.Graphics);
        }
    }

    class Program
    {
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}