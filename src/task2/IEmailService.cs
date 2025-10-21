 public interface IEmailService
    {
        void Send(string to, string subject, byte[] attachment, string filename);
    }

    public class DummyEmailService : IEmailService
    {
        private readonly ILogger _logger;
        public DummyEmailService(ILogger logger) => _logger = logger;
        public void Send(string to, string subject, byte[] attachment, string filename)
        {
            // Заглушка: логируем вызов
            _logger.Info($"[Email] Отправка '{filename}' -> {to} (subject: {subject}, size: {attachment?.Length ?? 0} bytes)");
        }
    }