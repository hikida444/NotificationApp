namespace NotificationApp.Interfaces
{
    public class FileAndUiLogger : IAppLogger
    {
        private readonly string _filePath = "notifications_log.txt";

        public event Action<string> OnLogUpdated;

        public void LogInfo(string message)
        {
            string log = $"[INFO] {DateTime.Now:HH:mm:ss} - {message}";
            WriteLog(log);
        }

        public void LogError(string error)
        {
            string log = $"[ERROR] {DateTime.Now:HH:mm:ss} - {error}";
            WriteLog(log);
        }

        private void WriteLog(string logMessage)
        {
            File.AppendAllText(_filePath, logMessage + Environment.NewLine);
            OnLogUpdated?.Invoke(logMessage);
        }
    }
}
