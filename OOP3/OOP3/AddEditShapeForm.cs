using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using OOP3;

namespace OOP3
{
    public partial class AddEditShapeForm : Form
    {
        private ComboBox _cmbShapeType;
        private TextBox[] _paramTextBoxes;
        private Label[] _paramLabels;
        private Button _btnColor;
        private Button _btnOK;
        private Button _btnCancel;
        private Color _selectedColor = Color.Black;
        private Panel _colorPreview;

        public Shape CreatedShape { get; private set; }
        private Shape _editingShape;
        private bool _isEditMode;

        // Constructor for adding a new shape
        public AddEditShapeForm()
        {
            _isEditMode = false;
            InitializeComponent();
            SetupUI();
            LoadShapeTypes();
        }

        // Constructor for editing an existing shape
        public AddEditShapeForm(Shape shapeToEdit) : this()
        {
            _isEditMode = true;
            _editingShape = shapeToEdit;
            this.Text = "Edit Shape";
            LoadShapeData();
        }

        // Sets up the UI components
        private void SetupUI()
        {
            this.Text = _isEditMode ? "Edit Shape" : "Add New Shape";
            this.Size = new Size(400, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Shape type combo box
            Label lblType = new Label
            {
                Text = "Shape Type:",
                Location = new Point(20, 20),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblType);

            _cmbShapeType = new ComboBox
            {
                Location = new Point(130, 18),
                Size = new Size(230, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbShapeType.SelectedIndexChanged += CmbShapeType_SelectedIndexChanged;
            this.Controls.Add(_cmbShapeType);

            // Parameter input fields
            _paramLabels = new Label[4];
            _paramTextBoxes = new TextBox[4];

            for (int i = 0; i < 4; i++)
            {
                _paramLabels[i] = new Label
                {
                    Location = new Point(20, 60 + i * 35),
                    Size = new Size(100, 20)
                };
                this.Controls.Add(_paramLabels[i]);

                _paramTextBoxes[i] = new TextBox
                {
                    Location = new Point(130, 58 + i * 35),
                    Size = new Size(230, 25)
                };
                this.Controls.Add(_paramTextBoxes[i]);
            }

            // Color selection
            Label lblColor = new Label
            {
                Text = "Color:",
                Location = new Point(20, 200),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblColor);

            _colorPreview = new Panel
            {
                Location = new Point(130, 198),
                Size = new Size(30, 25),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = _selectedColor
            };
            this.Controls.Add(_colorPreview);

            _btnColor = new Button
            {
                Text = "Choose Color",
                Location = new Point(170, 198),
                Size = new Size(190, 25)
            };
            _btnColor.Click += BtnColor_Click;
            this.Controls.Add(_btnColor);

            // OK and Cancel buttons
            _btnOK = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(200, 260),
                Size = new Size(75, 30)
            };
            _btnOK.Click += BtnOK_Click;
            this.Controls.Add(_btnOK);

            _btnCancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(285, 260),
                Size = new Size(75, 30)
            };
            this.Controls.Add(_btnCancel);

            this.AcceptButton = _btnOK;
            this.CancelButton = _btnCancel;
        }

        // Loads available shape types into the combo box
        private void LoadShapeTypes()
        {
            foreach (var shapeType in ShapeFactory.GetAvailableShapes())
            {
                _cmbShapeType.Items.Add(shapeType);
            }

            if (_cmbShapeType.Items.Count > 0)
                _cmbShapeType.SelectedIndex = 0;
        }

        // Loads data from the shape being edited
        private void LoadShapeData()
        {
            if (_editingShape == null) return;

            _selectedColor = _editingShape.GetColor();
            _colorPreview.BackColor = _selectedColor;

            // Set the shape type
            string shapeName = _editingShape.GetName();
            string russianName = GetRussianName(shapeName);
            _cmbShapeType.SelectedItem = russianName;

            // Fill in parameters based on shape type
            if (_editingShape is Line line)
            {
                _paramTextBoxes[0].Text = line.GetX1().ToString();
                _paramTextBoxes[1].Text = line.GetY1().ToString();
                _paramTextBoxes[2].Text = line.GetX2().ToString();
                _paramTextBoxes[3].Text = line.GetY2().ToString();
            }
            else if (_editingShape is Circle circle)
            {
                _paramTextBoxes[0].Text = circle.GetX().ToString();
                _paramTextBoxes[1].Text = circle.GetY().ToString();
                _paramTextBoxes[2].Text = (circle.GetWidth() / 2).ToString();
            }
            else if (_editingShape is Square square)
            {
                _paramTextBoxes[0].Text = square.GetX().ToString();
                _paramTextBoxes[1].Text = square.GetY().ToString();
                _paramTextBoxes[2].Text = square.GetWidth().ToString();
            }
            else if (_editingShape is Triangle triangle)
            {
                _paramTextBoxes[0].Text = triangle.GetX().ToString();
                _paramTextBoxes[1].Text = triangle.GetY().ToString();
                _paramTextBoxes[2].Text = triangle.GetWidth().ToString();
            }
            else // Rectangle or Ellipse
            {
                _paramTextBoxes[0].Text = _editingShape.GetX().ToString();
                _paramTextBoxes[1].Text = _editingShape.GetY().ToString();
                _paramTextBoxes[2].Text = _editingShape.GetWidth().ToString();
                _paramTextBoxes[3].Text = _editingShape.GetHeight().ToString();
            }
        }

        // Converts English shape name to Russian
        private string GetRussianName(string englishName)
        {
            switch (englishName)
            {
                case "Line": return "Линия";
                case "Rectangle": return "Прямоугольник";
                case "Square": return "Квадрат";
                case "Ellipse": return "Эллипс";
                case "Circle": return "Круг";
                case "Triangle": return "Треугольник";
                default: return englishName;
            }
        }

        // Updates parameter labels based on selected shape type
        private void CmbShapeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = _cmbShapeType.SelectedItem.ToString();

            // Hide all parameter fields first
            for (int i = 0; i < 4; i++)
            {
                _paramLabels[i].Visible = false;
                _paramTextBoxes[i].Visible = false;
                _paramTextBoxes[i].Text = "";
            }

            // Show and label fields based on shape type
            switch (selectedType)
            {
                case "Линия":
                    ShowParameters(new[] { "X1:", "Y1:", "X2:", "Y2:" });
                    break;
                case "Прямоугольник":
                case "Эллипс":
                    ShowParameters(new[] { "X:", "Y:", "Width:", "Height:" });
                    break;
                case "Квадрат":
                case "Круг":
                case "Треугольник":
                    ShowParameters(new[] { "X:", "Y:", "Size:" });
                    break;
            }
        }

        // Shows parameter fields with specified labels
        private void ShowParameters(string[] labels)
        {
            for (int i = 0; i < labels.Length; i++)
            {
                _paramLabels[i].Text = labels[i];
                _paramLabels[i].Visible = true;
                _paramTextBoxes[i].Visible = true;
            }
        }

        // Handles color selection
        private void BtnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = _selectedColor;
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    _selectedColor = colorDialog.Color;
                    _colorPreview.BackColor = _selectedColor;
                }
            }
        }

        // Validates input and creates the shape
        private void BtnOK_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedType = _cmbShapeType.SelectedItem.ToString();
                int[] parameters = GetParameters(selectedType);

                // Create the shape using the factory
                CreatedShape = ShapeFactory.CreateShape(selectedType, parameters);

                // Set the color using reflection or recreate with color
                CreatedShape = RecreateShapeWithColor(CreatedShape, _selectedColor);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating shape: {ex.Message}", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
            }
        }

        // Extracts and validates parameters from text boxes
        private int[] GetParameters(string shapeType)
        {
            int paramCount = shapeType == "Линия" || shapeType == "Прямоугольник" ||
                            shapeType == "Эллипс" ? 4 : 3;

            int[] parameters = new int[paramCount];

            for (int i = 0; i < paramCount; i++)
            {
                if (!int.TryParse(_paramTextBoxes[i].Text, out parameters[i]))
                {
                    throw new ArgumentException($"Invalid value for {_paramLabels[i].Text}");
                }
            }

            return parameters;
        }

        // Recreates a shape with the selected color
        private Shape RecreateShapeWithColor(Shape shape, Color color)
        {
            if (shape is Line line)
                return new Line(line.GetX1(), line.GetY1(), line.GetX2(), line.GetY2(), color);
            else if (shape is Circle circle)
                return new Circle(circle.GetX(), circle.GetY(), circle.GetWidth() / 2, color);
            else if (shape is Square square)
                return new Square(square.GetX(), square.GetY(), square.GetWidth(), color);
            else if (shape is Triangle triangle)
                return new Triangle(triangle.GetX(), triangle.GetY(), triangle.GetWidth(), color);
            else if (shape is Ellipse ellipse)
                return new Ellipse(ellipse.GetX(), ellipse.GetY(), ellipse.GetWidth(),
                    ellipse.GetHeight(), color);
            else if (shape is RectangleShape rect)
                return new RectangleShape(rect.GetX(), rect.GetY(), rect.GetWidth(),
                    rect.GetHeight(), color);

            return shape;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // AddEditShapeForm
            // 
            this.ClientSize = new System.Drawing.Size(400, 350);
            this.MaximizeBox = false;
            this.Name = "AddEditShapeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);

        }
    }
}