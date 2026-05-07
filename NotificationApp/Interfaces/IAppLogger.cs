namespace NotificationApp
{
    public interface IAppLogger
    {
        void LogInfo(string message);
        void LogError(string error);
        event Action<string> OnLogUpdated;
    }
}
