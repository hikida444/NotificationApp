namespace NotificationApp
{
    public class SmsService : INotificationService
    {
        private readonly IAppLogger _logger;
        public string ServiceName => "SMS";

        public SmsService(IAppLogger logger) => _logger = logger;

        public void Send(string message)
        {
            if (message.Equals("El Psy Kongroo", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogInfo($"[{ServiceName}] D-Mail успешно отправлен в прошлое. Изменение мировой линии..."); //отсылка на Врата Штейна 
                return;
            }

            _logger.LogInfo($"[{ServiceName}] СМС доставлено: {message}");
        }
    }
}
