using OOP6.PluginCore;
using System;
using System.Windows.Forms;

namespace OOP6
{
    public partial class SettingsForm : Form
    {
        private DataProcessorPluginManager _processorManager;
        public IDataProcessorPlugin SelectedProcessor { get; private set; }

        public SettingsForm(DataProcessorPluginManager processorManager, IDataProcessorPlugin currentProcessor)
        {
            InitializeComponent();
            _processorManager = processorManager;
            SelectedProcessor = currentProcessor;

            LoadProcessors();
        }

        private void LoadProcessors()
        {
            lstProcessors.Items.Clear();

            foreach (var processor in _processorManager.GetAllProcessors())
            {
                int index = lstProcessors.Items.Add(processor.ProcessorName);

                if (processor == SelectedProcessor)
                {
                    lstProcessors.SelectedIndex = index;
                }
            }

            if (lstProcessors.SelectedIndex >= 0)
            {
                ShowProcessorInfo();
            }
        }

        private void lstProcessors_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowProcessorInfo();
        }

        private void ShowProcessorInfo()
        {
            if (lstProcessors.SelectedIndex < 0) return;

            string processorName = lstProcessors.SelectedItem.ToString();
            var processor = _processorManager.GetProcessor(processorName);

            if (processor != null)
            {
                lblDescription.Text = $"Описание: {processor.Description}";
                lblExtension.Text = $"Расширение: {processor.FileExtension}";
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (lstProcessors.SelectedIndex >= 0)
            {
                string processorName = lstProcessors.SelectedItem.ToString();
                SelectedProcessor = _processorManager.GetProcessor(processorName);
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Выберите процессор!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}