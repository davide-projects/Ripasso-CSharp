namespace Membri_statici
{
    public class Session
    {
        private static int _totalSessions = 0;
        public static int GetTotalSessions() => _totalSessions;
        public int SessionId { get; }
        public string UserName { get; } = string.Empty;
        public DateTime CreatedAt { get; } = DateTime.Now;

        public Session(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new ArgumentException("Username Richiesto", nameof(userName));
            }

            _totalSessions++;
            SessionId = _totalSessions;
            UserName = userName.Trim();

        }

        public string GetInfo()
        {
            return $"SessionId: {SessionId}\n" +
                $"Username: {UserName}\n" +
                $"Created at: {CreatedAt:HH:mm:ss}";
        }
    }
}
