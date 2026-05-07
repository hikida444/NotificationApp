using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationApp
{
    public class NotificationSender
    {
        private readonly INotificationService _service;
        private readonly IAppLogger _logger;

        public NotificationSender(INotificationService service, IAppLogger logger)
        {
            _service = service;
            _logger = logger;
        }

        public void Execute(string message)
        {
            try
            {
                _service.Send(message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Сбой в {_service.ServiceName}: {ex.Message}");
                throw;
            }
        }
    }
}
