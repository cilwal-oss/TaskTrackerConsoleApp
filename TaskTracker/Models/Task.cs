namespace TaskTracker.Models
{
    /// <summary>
    /// A single piece of work in a project, with an owner and a deadline.
    /// </summary>
    public class Task
    {
        // Identifies the task. No setter, so it can't change after creation.
        public int Id { get; }

        // Short description of the work.
        public string Title { get; set; }

        // Deadline, used for sorting and the overdue and upcoming reports.
        public DateTime DueDate { get; set; }

        // Person responsible for the task.
        public string Assignee { get; set; }

        // How urgent the task is.
        public Priority Priority { get; set; }

        // Current stage of the work.
        public TaskStatus Status { get; set; }

        /// <summary>
        /// Creates a new task. Every new task starts as ToDo.
        /// </summary>
        public Task(int id, string title, DateTime dueDate, string assignee, Priority priority)
        {
            Id = id;
            Title = title;
            DueDate = dueDate;
            Assignee = assignee;
            Priority = priority;
            Status = TaskStatus.ToDo;
        }
    }
}