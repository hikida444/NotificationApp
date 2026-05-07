using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace NotificationApp
{
    public partial class MainForm : Form
    {
        private readonly IEnumerable<INotificationService> _services;
        private readonly IAppLogger _logger;
        public MainForm(IEnumerable<INotificationService> services, IAppLogger logger)
        {
            InitializeComponent();
            _services = services;
            _logger = logger;
            _logger.OnLogUpdated += UpdateLogDisplay;
            this.Load += MainForm_Load;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            if (_services != null && _services.Any())
            {
                comboBoxServices.DataSource = _services.Select(s => s.ServiceName).ToList();
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text;
            string selectedService = comboBoxServices.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(message))
            {
                _logger.LogError("Попытка отправить пустое сообщение.");
                MessageBox.Show("Сообщение не может быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var serviceToUse = _services.FirstOrDefault(s => s.ServiceName == selectedService);

            if (serviceToUse != null)
            {
                var senderObj = new NotificationSender(serviceToUse, _logger);

                try
                {
                    senderObj.Execute(message);
                    txtMessage.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось отправить уведомление:\n{ex.Message}", "Сбой", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateLogDisplay(string logMessage)
        {
            if (rtbLogs.InvokeRequired)
            {
                rtbLogs.Invoke(new Action(() => UpdateLogDisplay(logMessage)));
            }
            else
            {
                rtbLogs.AppendText($"{logMessage}{Environment.NewLine}");
                rtbLogs.ScrollToCaret();
            }
        }

        private void comboBoxServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxServices.SelectedItem != null)
            {
                string selectedService = comboBoxServices.SelectedItem.ToString();
                _logger.LogInfo($"Пользователь выбрал сервис: {selectedService}");
            }
        }
    }
}
