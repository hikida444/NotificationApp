namespace NotificationApp
{
    public class PushNotificationService : INotificationService
    {
        private readonly IAppLogger _logger;
        public string ServiceName => "Push";

        public PushNotificationService(IAppLogger logger) => _logger = logger;

        public void Send(string message) 
        {
            if (new Random().Next(1, 5) == 1)
            {
                throw new Exception("Таймаут соединения с сервером. Попробуйте снова.");
            }

            _logger.LogInfo($"[{ServiceName}] Пуш-уведомление отправлено на устройство: {message}");
        }
    }
}
