using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Services
{
    /// <summary>
    /// The task operations of the app. Storage and logging are passed in (Dependency Injection).
    /// </summary>
    public class TaskService
    {
        private const int UpcomingDays = 7;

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

            int id = NextId(tasks);

            var task = new Task(id, title.Trim(), dueDate, assignee.Trim(), priority);
            tasks.Add(task);
            repository.Save(tasks);
            logger.Log($"Added task {task.Id}: {task.Title}");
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
                    logger.Log($"Task {id} status changed to {status}");
                    return true;
                }
            }

            logger.Log($"Status update failed: no task with Id {id}");
            return false;
        }

        /// <summary>
        /// Finds tasks whose title or assignee contains the keyword, ignoring case.
        /// </summary>
        public List<Task> Search(string keyword)
        {
            var matches = new List<Task>();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return matches;
            }

            string text = keyword.Trim();

            // Linear search: check every task once.
            foreach (Task task in repository.Load())
            {
                if (task.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
                    || task.Assignee.Contains(text, StringComparison.OrdinalIgnoreCase))
                {
                    matches.Add(task);
                }
            }

            logger.Log($"Searched for '{text}': {matches.Count} found");
            return matches;
        }

        /// <summary>
        /// Returns all tasks, highest priority first.
        /// </summary>
        public List<Task> SortByPriority()
        {
            List<Task> tasks = repository.Load();

            // Insertion sort: the tasks before index i are already in order.
            for (int i = 1; i < tasks.Count; i++)
            {
                Task current = tasks[i];
                int j = i - 1;

                // Move lower priorities one place right. Equal ones stay, so they keep their order.
                while (j >= 0 && ShouldMoveDown(tasks[j], current))
                {
                    tasks[j + 1] = tasks[j];
                    j--;
                }

                tasks[j + 1] = current;
            }

            logger.Log($"Sorted {tasks.Count} tasks by priority");
            return tasks;
        }

        /// <summary>
        /// Returns all tasks, earliest due date first.
        /// </summary>
        public List<Task> SortByDueDate()
        {
            List<Task> tasks = repository.Load().OrderBy(t => t.DueDate).ToList();
            logger.Log($"Sorted {tasks.Count} tasks by due date");
            return tasks;
        }

        /// <summary>
        /// Returns unfinished tasks whose due date has passed.
        /// </summary>
        public List<Task> GetOverdue()
        {
            var overdue = new List<Task>();

            foreach (Task task in SortByDueDate())
            {
                // Compare dates only, so a task due today is not overdue yet.
                if (IsOpen(task) && task.DueDate.Date < DateTime.Today)
                {
                    overdue.Add(task);
                }
            }

            return overdue;
        }

        /// <summary>
        /// Returns unfinished tasks due from today up to UpcomingDays ahead.
        /// </summary>
        public List<Task> GetUpcoming()
        {
            var upcoming = new List<Task>();
            DateTime lastDay = DateTime.Today.AddDays(UpcomingDays);

            foreach (Task task in SortByDueDate())
            {
                if (IsOpen(task)
                    && task.DueDate.Date >= DateTime.Today
                    && task.DueDate.Date < lastDay)
                {
                    upcoming.Add(task);
                }
            }

            return upcoming;
        }

        /// <summary>
        /// Writes the overdue and upcoming tasks to a text file.
        /// </summary>
        public void ExportReport(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            var lines = new List<string> { $"Task report, {DateTime.Now:yyyy-MM-dd HH:mm}" };
            AddSection(lines, "Overdue", GetOverdue());
            AddSection(lines, $"Upcoming (next {UpcomingDays} days)", GetUpcoming());

            try
            {
                File.WriteAllLines(filePath, lines);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                logger.Log($"Report export failed: {ex.Message}");
                throw new InvalidOperationException($"Could not write the report to {filePath}.", ex);
            }

            logger.Log($"Exported report to {filePath}");
        }

        // One above the highest Id, so two tasks never share one.
        private static int NextId(List<Task> tasks) => tasks.Count + 1;

        // True if the task on the left has a lower priority. Equal ones stay, so they keep their order.
        private static bool ShouldMoveDown(Task left, Task current) => left.Priority <= current.Priority;

        // Anything not Done still needs work.
        private static bool IsOpen(Task task) => task.Status != TaskStatus.Done;

        // Adds a heading and one line per task.
        private static void AddSection(List<string> lines, string heading, List<Task> tasks)
        {
            lines.Add("");
            lines.Add($"{heading}: {tasks.Count}");

            foreach (Task task in tasks)
            {
                lines.Add($"  {task.DueDate:yyyy-MM-dd}  {task.Title} ({task.Assignee}, {task.Priority}, {task.Status})");
            }
        }
    }
}
