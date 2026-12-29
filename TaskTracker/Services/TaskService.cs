using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Services
{
    /// <summary>
    /// The task operations of the app. Storage and logging are passed in (Dependency Injection).
    /// </summary>
    public class TaskService
    {
        private readonly ITaskRepository repository;
        private readonly ILogger logger;

        public TaskService(ITaskRepository repository, ILogger logger)
        {
            this.repository = repository;
            this.logger = logger;
        }

        /// <summary>
        /// Creates a task with the next free Id and saves it.
        /// </summary>
        public Task AddTask(string title, DateTime dueDate, string assignee, Priority priority)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            ArgumentException.ThrowIfNullOrWhiteSpace(assignee);
            if (dueDate == default)
            {
                throw new ArgumentException("A due date is required.", nameof(dueDate));
            }
            if (!Enum.IsDefined(priority))
            {
                throw new ArgumentOutOfRangeException(nameof(priority));
            }

            List<Task> tasks = repository.Load();

            // One above the highest Id, so two tasks never share one.
            int id = tasks.Count == 0 ? 1 : tasks.Max(t => t.Id) + 1;

            var task = new Task(id, title.Trim(), dueDate, assignee.Trim(), priority);
            tasks.Add(task);
            repository.Save(tasks);
            return task;
        }

        /// <summary>
        /// Changes a task's status. Returns false if no task has that Id.
        /// </summary>
        public bool UpdateStatus(int id, TaskStatus status)
        {
            if (!Enum.IsDefined(status))
            {
                throw new ArgumentOutOfRangeException(nameof(status));
            }

            List<Task> tasks = repository.Load();

            foreach (Task task in tasks)
            {
                if (task.Id == id)
                {
                    task.Status = status;
                    repository.Save(tasks);
                    return true;
                }
            }

            return false;
        }
    }
}
