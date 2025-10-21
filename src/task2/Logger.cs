  public interface ILogger
    {
        void Info(string msg);
        void Warn(string msg);
        void Error(string msg, Exception ex = null);
    }

    public class ConsoleLogger : ILogger
    {
        public void Info(string msg) => Console.WriteLine($"[I] {msg}");
        public void Warn(string msg) => Console.WriteLine($"[W] {msg}");
        public void Error(string msg, Exception ex = null)
        {
            Console.WriteLine($"[E] {msg}");
            if (ex != null) Console.WriteLine(ex);
        }
    }
