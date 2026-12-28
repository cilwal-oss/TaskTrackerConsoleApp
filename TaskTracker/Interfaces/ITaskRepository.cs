using TaskTracker.Models;

namespace TaskTracker.Interfaces
{
    /// <summary>
    /// What any task storage must be able to do, whether it uses JSON, a database or memory.
    /// </summary>
    public interface ITaskRepository
    {
        // Returns all saved tasks.
        List<Task> Load();

        // Replaces the saved tasks with this list.
        void Save(List<Task> tasks);
    }
}
