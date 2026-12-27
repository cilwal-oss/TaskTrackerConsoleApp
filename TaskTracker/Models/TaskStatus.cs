namespace TaskTracker.Models
{
    /// <summary>
    /// Restricts a task to a fixed set of states, preventing invalid values.
    /// </summary>
    public enum TaskStatus
    {
        ToDo,
        InProgress,
        Done
    }
}