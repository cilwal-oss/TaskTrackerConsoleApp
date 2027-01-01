using TaskTracker.Interfaces;

namespace TaskTracker.Tests
{
    // Remembers messages, so a test can check what was logged.
    public class FakeLogger : ILogger
    {
        public List<string> Messages { get; } = new();

        public void Log(string message) => Messages.Add(message);
    }
}
