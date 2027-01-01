using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Tests
{
    // Keeps tasks in memory, so tests never touch a real file.
    public class FakeTaskRepository : ITaskRepository
    {
        private List<Task> tasks = new();

        public List<Task> Load() => tasks;

        public void Save(List<Task> newTasks) => tasks = newTasks;
    }
}
