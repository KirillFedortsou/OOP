using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using OOP3;

namespace OOP3
{
    public partial class Form1 : Form
    {
        private ShapeList _shapeList;
        private PictureBox _pictureBox;
        private ListBox _shapeListBox;
        private Button _btnAdd;
        private Button _btnEdit;
        private Button _btnDelete;
        private Button _btnSave;
        private Button _btnLoad;
        private Button _btnClear;

        public Form1()
        {
            InitializeComponent();
            _shapeList = new ShapeList();
            SetupUI();
        }

        // Sets up the user interface components
        private void SetupUI()
        {
            this.Text = "Shape Editor - XML Serialization";
            this.Size = new Size(1000, 600);

            // Picture box for drawing shapes
            _pictureBox = new PictureBox
            {
                Location = new Point(10, 10),
                Size = new Size(600, 500),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            _pictureBox.Paint += PictureBox_Paint;
            this.Controls.Add(_pictureBox);

            // ListBox to display shapes
            _shapeListBox = new ListBox
            {
                Location = new Point(620, 10),
                Size = new Size(350, 400)
            };
            this.Controls.Add(_shapeListBox);

            // Add button
            _btnAdd = new Button
            {
                Text = "Add Shape",
                Location = new Point(620, 420),
                Size = new Size(110, 30)
            };
            _btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(_btnAdd);

            // Edit button
            _btnEdit = new Button
            {
                Text = "Edit Shape",
                Location = new Point(740, 420),
                Size = new Size(110, 30)
            };
            _btnEdit.Click += BtnEdit_Click;
            this.Controls.Add(_btnEdit);

            // Delete button
            _btnDelete = new Button
            {
                Text = "Delete Shape",
                Location = new Point(860, 420),
                Size = new Size(110, 30)
            };
            _btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(_btnDelete);

            // Save to XML button
            _btnSave = new Button
            {
                Text = "Save to XML",
                Location = new Point(620, 460),
                Size = new Size(110, 30)
            };
            _btnSave.Click += BtnSave_Click;
            this.Controls.Add(_btnSave);

            // Load from XML button
            _btnLoad = new Button
            {
                Text = "Load from XML",
                Location = new Point(740, 460),
                Size = new Size(110, 30)
            };
            _btnLoad.Click += BtnLoad_Click;
            this.Controls.Add(_btnLoad);

            // Clear all button
            _btnClear = new Button
            {
                Text = "Clear All",
                Location = new Point(860, 460),
                Size = new Size(110, 30)
            };
            _btnClear.Click += BtnClear_Click;
            this.Controls.Add(_btnClear);
        }

        // Redraws the picture box with all shapes
        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            _shapeList.DrawAll(e.Graphics);
        }

        // Refreshes the display of shapes
        private void RefreshDisplay()
        {
            _shapeListBox.Items.Clear();
            foreach (var description in _shapeList.GetAllDescriptions())
            {
                _shapeListBox.Items.Add(description);
            }
            _pictureBox.Invalidate();
        }

        // Handles adding a new shape
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditShapeForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                _shapeList.AddShape(addForm.CreatedShape);
                RefreshDisplay();
            }
        }

        // Handles editing an existing shape
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            int selectedIndex = _shapeListBox.SelectedIndex;
            if (selectedIndex < 0)
            {
                MessageBox.Show("Please select a shape to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Shape selectedShape = _shapeList.GetShape(selectedIndex);
            var editForm = new AddEditShapeForm(selectedShape);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                _shapeList.UpdateShape(selectedIndex, editForm.CreatedShape);
                RefreshDisplay();
            }
        }

        // Handles deleting a shape
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            int selectedIndex = _shapeListBox.SelectedIndex;
            if (selectedIndex < 0)
            {
                MessageBox.Show("Please select a shape to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this shape?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _shapeList.RemoveAt(selectedIndex);
                RefreshDisplay();
            }
        }

        // Handles saving shapes to XML file
        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                sfd.DefaultExt = "xml";
                sfd.Title = "Save Shapes to XML";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _shapeList.SaveToXml(sfd.FileName);
                        MessageBox.Show("Shapes saved successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving file: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Handles loading shapes from XML file
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                ofd.Title = "Load Shapes from XML";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _shapeList.LoadFromXml(ofd.FileName);
                        RefreshDisplay();
                        MessageBox.Show("Shapes loaded successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading file: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Handles clearing all shapes
        private void BtnClear_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to clear all shapes?",
                "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _shapeList.Clear();
                RefreshDisplay();
            }
        }
    }
}