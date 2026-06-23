using OOP2;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OOP2
{
    public partial class MainForm : Form
    {
        private ShapeList _shapeList;
        private PictureBox pictureBox;
        private ComboBox cmbShapeType;
        private Button btnClear;
        private Label lblStatus;

        private bool _isDrawing = false;
        private Point _startPoint;
        private string _currentShapeType;

        public MainForm()
        {
            InitializeComponent();
            _shapeList = new ShapeList();
            InitializeControls();
            InitializeShapes();
        }
       
        private void InitializeControls()
        {
            this.Text = "Графический редактор";
            this.Size = new Size(900, 700);

            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };
            this.Controls.Add(pictureBox);

            Panel controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.LightSteelBlue,
                Padding = new Padding(10)
            };

            Label lblShape = new Label
            {
                Text = "Фигура:",
                Location = new Point(10, 25),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            controlPanel.Controls.Add(lblShape);

            cmbShapeType = new ComboBox
            {
                Location = new Point(80, 22),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10)
            };
            cmbShapeType.Items.AddRange(ShapeFactory.GetAvailableShapes().ToArray());
            cmbShapeType.SelectedIndex = 0;
            controlPanel.Controls.Add(cmbShapeType);

            lblStatus = new Label
            {
                Location = new Point(250, 25),
                AutoSize = true,
                Font = new Font("Arial", 10),
                Text = "Выберите фигуру и нарисуйте её на холсте (зажать ЛКМ и тянуть)"
            };
            controlPanel.Controls.Add(lblStatus);

            btnClear = new Button
            {
                Text = "Очистить холст",
                Location = new Point(controlPanel.Width - 120, 45),
                AutoSize = true,
                Font = new Font("Arial", 9)
            };
            btnClear.Click += BtnClear_Click;
            controlPanel.Controls.Add(btnClear);

            this.Controls.Add(controlPanel);
            controlPanel.BringToFront();

            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;
            pictureBox.Paint += PictureBox_Paint;
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            _shapeList.Clear();
            pictureBox.Invalidate();
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _isDrawing = true;
            _startPoint = e.Location;
            _currentShapeType = cmbShapeType.SelectedItem?.ToString();
            lblStatus.Text = $"Рисование \"{_currentShapeType}\"...";
        }

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDrawing) return;
            pictureBox.Invalidate();
            using (Graphics g = pictureBox.CreateGraphics())
            {
                DrawShapeOutline(g, _startPoint, e.Location, _currentShapeType);
            }
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (!_isDrawing) return;
            _isDrawing = false;
            Point endPoint = e.Location;

            if (Math.Abs(endPoint.X - _startPoint.X) < 5 && Math.Abs(endPoint.Y - _startPoint.Y) < 5)
            {
                lblStatus.Text = "Слишком маленькая фигура. Попробуйте ещё раз.";
                pictureBox.Invalidate();
                return;
            }

            try
            {
                int[] parameters = CalculateParameters(_currentShapeType, _startPoint, endPoint);
                Shape newShape = ShapeFactory.CreateShape(_currentShapeType, parameters);
                _shapeList.AddShape(newShape);
                lblStatus.Text = $"Фигура \"{_currentShapeType}\" добавлена.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании фигуры: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка создания фигуры.";
            }
            pictureBox.Invalidate();
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);
            _shapeList.DrawAll(e.Graphics);

            using (Font font = new Font("Arial", 10))
            using (Brush brush = new SolidBrush(Color.Gray))
            {
                e.Graphics.DrawString($"Всего фигур: {_shapeList.Count}", font, brush, 10, pictureBox.Height - 30);
            }
        }

        private void DrawShapeOutline(Graphics g, Point start, Point end, string shapeType)
        {
            int x = Math.Min(start.X, end.X);
            int y = Math.Min(start.Y, end.Y);
            int width = Math.Abs(end.X - start.X);
            int height = Math.Abs(end.Y - start.Y);

            using (Pen pen = new Pen(Color.Gray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            {
                switch (shapeType)
                {
                    case "Линия": g.DrawLine(pen, start, end); break;
                    case "Прямоугольник": g.DrawRectangle(pen, x, y, width, height); break;
                    case "Квадрат": g.DrawRectangle(pen, x, y, Math.Max(width, height), Math.Max(width, height)); break;
                    case "Эллипс": g.DrawEllipse(pen, x, y, width, height); break;
                    case "Круг": g.DrawEllipse(pen, x, y, Math.Max(width, height), Math.Max(width, height)); break;
                    case "Треугольник":
                        int side = Math.Max(width, height);
                        Point[] pts = { new Point(x + side / 2, y), new Point(x, y + side), new Point(x + side, y + side) };
                        g.DrawPolygon(pen, pts);
                        break;
                }
            }
        }

        private int[] CalculateParameters(string shapeType, Point start, Point end)
        {
            int x = Math.Min(start.X, end.X);
            int y = Math.Min(start.Y, end.Y);
            int width = Math.Abs(end.X - start.X);
            int height = Math.Abs(end.Y - start.Y);

            switch (shapeType)
            {
                case "Линия": return new int[] { start.X, start.Y, end.X, end.Y };
                case "Прямоугольник": case "Эллипс": return new int[] { x, y, width, height };
                case "Квадрат": return new int[] { x, y, Math.Max(width, height) };
                case "Круг": return new int[] { x, y, Math.Max(width, height) / 2 };
                case "Треугольник": return new int[] { x, y + Math.Max(width, height), Math.Max(width, height) };
                default: throw new ArgumentException($"Неизвестный тип фигуры: {shapeType}");
            }
        }

        private void InitializeShapes()
        {
            _shapeList.AddShape(new Line(50, 50, 200, 150, Color.Black));
            _shapeList.AddShape(new RectangleShape(250, 50, 120, 80, Color.Red));
            _shapeList.AddShape(new Square(400, 50, 80, Color.Blue));
            _shapeList.AddShape(new Ellipse(50, 200, 150, 80, Color.Green));
            _shapeList.AddShape(new Circle(250, 220, 50, Color.Orange));
            _shapeList.AddShape(new Triangle(450, 200, 100, Color.Purple));
            pictureBox?.Invalidate();
        }
    }
}