namespace NotificationApp
{
    public class EmailService : INotificationService
    {
        private readonly IAppLogger _logger;
        public string ServiceName => "Email";

        public EmailService(IAppLogger logger) => _logger = logger;

        public void Send(string message)
        {
            if (message.Equals("Lumon", StringComparison.OrdinalIgnoreCase)) 
            {
                _logger.LogInfo($"[{ServiceName}] Добро пожаловать на этаж разделенных. Работа важна."); // из сериала "разделение"
                return;
            }

            _logger.LogInfo($"[{ServiceName}] Письмо успешно отправлено: {message}");
        }
    }
}
