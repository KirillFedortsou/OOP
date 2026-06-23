using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOP_Shapes
{
    public partial class MainForm : Form
    {
        private ShapeList _shapeList;

        private Button btnDraw;
        private PictureBox pictureBox;

        public MainForm()
        {
            InitializeComponent();

            SetupControls();

            _shapeList = new ShapeList();

            InitializeShapes();
        }

        private void SetupControls()
        {
            if (btnDraw != null) return;

            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            this.Controls.Add(pictureBox);
            pictureBox.Controls.Add(btnDraw);

            pictureBox.Paint += PictureBox_Paint;
        }

        private void InitializeShapes()
        {
            _shapeList.AddShape(new Line(50, 50, 200, 150, Color.Black));

            _shapeList.AddShape(new RectangleShape(250, 50, 120, 80, Color.Red));

            _shapeList.AddShape(new Square(400, 50, 80, Color.Blue));

            _shapeList.AddShape(new Ellipse(50, 200, 150, 80, Color.Green));

            _shapeList.AddShape(new Circle(250, 220, 50, Color.Orange));

            _shapeList.AddShape(new Triangle(450, 200, 100, Color.Purple));
        }

        private void BtnDraw_Click(object sender, EventArgs e)
        {
            pictureBox.Invalidate();
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);

            _shapeList.DrawAll(e.Graphics);

            using (Font font = new Font("Arial", 10))
            using (Brush brush = new SolidBrush(Color.Gray))
            {
                e.Graphics.DrawString("Всего фигур: 6", font, brush, 10, pictureBox.Height - 30);
            }
        }
    }
}