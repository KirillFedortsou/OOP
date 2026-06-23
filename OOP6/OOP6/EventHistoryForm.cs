using System;
using System.Windows.Forms;
using System.Linq;
using OOP6.Patterns;

namespace OOP6
{
    public partial class EventHistoryForm : Form
    {
        public EventHistoryForm()
        {
            InitializeComponent();
            LoadEventHistory();
        }

        private void LoadEventHistory()
        {
            lstEvents.Items.Clear();
            var history = EventNotifier.Instance.GetEventHistory();

            lblEventCount.Text = $"Всего событий: {history.Count}";

            // Показываем события в обратном порядке (новые сверху)
            foreach (var evt in history.Reverse())
            {
                lstEvents.Items.Add($"[{evt.Timestamp:HH:mm:ss}] [{evt.Type}] {evt.Message}");
            }

            if (lstEvents.Items.Count > 0)
            {
                lstEvents.SelectedIndex = 0;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEventHistory();
            MessageBox.Show("История событий обновлена!", "Обновление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Это действие очистит только отображаемый список.\nСам лог-файл останется нетронутым.\n\nПродолжить?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                lstEvents.Items.Clear();
                lblEventCount.Text = "Всего событий: 0";
            }
        }

        private void lstEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Можно добавить дополнительную информацию о выбранном событии
            if (lstEvents.SelectedIndex >= 0)
            {
                toolStripStatusLabel1.Text = $"Выбрано событие #{lstEvents.SelectedIndex + 1}";
            }
        }
    }
}