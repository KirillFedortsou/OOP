using OOP4;
using OOP4.PluginCore;
using OOP4;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace OOP4
{
    public partial class Form1 : Form
    {
        private ShapeList _shapeList;
        private PictureBox pictureBox;
        private ComboBox cmbShapeType;
        private Button btnClear;
        private Label lblStatus;
        private Label lblPluginInfo;
        private PluginManager _pluginManager;

        private bool _isDrawing = false;
        private Point _startPoint;
        private string _currentShapeType;

        public Form1()
        {
            InitializeComponent();
            _shapeList = new ShapeList();

            // Initialize plugin system
            string pluginPath = Path.Combine(Application.StartupPath, "Plugins");
            _pluginManager = new PluginManager(pluginPath);

            InitializeControls();
            LoadPlugins();
            InitializeShapes();
        }

        /// <summary>
        /// Loads all plugins from the Plugins directory and registers them.
        /// </summary>
        private void LoadPlugins()
        {
            try
            {
                int count = _pluginManager.LoadPlugins();
                _pluginManager.RegisterPlugins();

                // Update combo box with plugin shapes
                cmbShapeType.Items.Clear();
                cmbShapeType.Items.AddRange(ShapeFactory.GetAvailableShapes().ToArray());
                if (cmbShapeType.Items.Count > 0)
                    cmbShapeType.SelectedIndex = 0;

                // Update plugin info label
                lblPluginInfo.Text = $"Загружено плагинов: {count}";
                lblPluginInfo.ForeColor = count > 0 ? Color.Green : Color.Gray;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке плагинов: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeControls()
        {
            this.Text = "Графический редактор с плагинами";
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
                Height = 90,
                BackColor = Color.LightSteelBlue,
                Padding = new Padding(10)
            };

            Label lblShape = new Label
            {
                Text = "Фигура:",
                Location = new Point(10, 15),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            controlPanel.Controls.Add(lblShape);

            cmbShapeType = new ComboBox
            {
                Location = new Point(80, 12),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10)
            };
            cmbShapeType.Items.AddRange(ShapeFactory.GetAvailableShapes().ToArray());
            if (cmbShapeType.Items.Count > 0)
                cmbShapeType.SelectedIndex = 0;
            controlPanel.Controls.Add(cmbShapeType);

            // Plugin info label
            lblPluginInfo = new Label
            {
                Location = new Point(250, 15),
                AutoSize = true,
                Font = new Font("Arial", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                Text = "Загружено плагинов: 0"
            };
            controlPanel.Controls.Add(lblPluginInfo);

            // Button to reload plugins
            Button btnReloadPlugins = new Button
            {
                Text = "Обновить плагины",
                Location = new Point(400, 10),
                AutoSize = true,
                Font = new Font("Arial", 9)
            };
            btnReloadPlugins.Click += (s, e) => LoadPlugins();
            controlPanel.Controls.Add(btnReloadPlugins);

            lblStatus = new Label
            {
                Location = new Point(10, 45),
                AutoSize = true,
                Font = new Font("Arial", 10),
                Text = "Выберите фигуру и нарисуйте её на холсте (зажать ЛКМ и тянуть)"
            };
            controlPanel.Controls.Add(lblStatus);

            btnClear = new Button
            {
                Text = "Очистить холст",
                Location = new Point(10, 65),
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
                lblStatus.Text = $"Фигура \"{_currentShapeType}\" добавлена. Всего: {_shapeList.Count}";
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

        /// <summary>
        /// Draws a preview outline during mouse drag.
        /// Checks if a plugin provides custom preview drawing.
        /// </summary>
        private void DrawShapeOutline(Graphics g, Point start, Point end, string shapeType)
        {
            // Check if this is a plugin shape
            IShapePlugin plugin = _pluginManager.GetPlugin(shapeType);
            if (plugin != null)
            {
                plugin.DrawPreview(g, start, end);
                return;
            }

            // Default preview drawing for built-in shapes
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

        /// <summary>
        /// Calculates parameters for shape creation based on drag points.
        /// Checks if a plugin provides custom parameter calculation.
        /// </summary>
        private int[] CalculateParameters(string shapeType, Point start, Point end)
        {
            // Check if this is a plugin shape
            IShapePlugin plugin = _pluginManager.GetPlugin(shapeType);
            if (plugin != null)
            {
                return plugin.CalculateParameters(start, end);
            }

            // Default parameter calculation for built-in shapes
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