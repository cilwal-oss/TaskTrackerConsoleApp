using TaskTracker.Interfaces;

namespace TaskTracker.Utilities
{
    /// <summary>
    /// Writes log messages to a text file.
    /// </summary>
    public class FileLogger : ILogger
    {
        private readonly string filePath;

        public FileLogger(string filePath)
        {
            this.filePath = filePath;
        }

        public void Log(string message)
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}";

            try
            {
                File.AppendAllText(filePath, line);
            }
            // A failed log should not crash the app.
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Console.WriteLine($"Could not write to the log: {ex.Message}");
            }
        }
    }
}