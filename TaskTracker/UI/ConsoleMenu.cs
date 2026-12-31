using TaskTracker.Models;
using TaskTracker.Services;
using TaskTracker.Utilities;

namespace TaskTracker.UI
{
    /// <summary>
    /// The console menu. It only handles input and output; the work is done by TaskService.
    /// </summary>
    public class ConsoleMenu
    {
        private readonly TaskService service;

        public ConsoleMenu(TaskService service)
        {
            this.service = service;
        }

        /// <summary>
        /// Shows the menu until the user chooses to exit.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                ShowOptions();
                string choice = InputHelper.ReadText("Choose an option: ");

                if (choice == "0")
                {
                    return;
                }

                try
                {
                    Handle(choice);
                }
                catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
                {
                    // Bad data or a file problem: report it and keep the app running.
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private static void ShowOptions()
        {
            Console.WriteLine();
            Console.WriteLine("=== Task Tracker ===");
            Console.WriteLine("1. Add task");
            Console.WriteLine("2. List by due date");
            Console.WriteLine("3. List by priority");
            Console.WriteLine("4. Update status");
            Console.WriteLine("5. Search");
            Console.WriteLine("6. Overdue tasks");
            Console.WriteLine("7. Upcoming tasks");
            Console.WriteLine("8. Export report");
            Console.WriteLine("0. Exit");
        }

        private void Handle(string choice)
        {
            switch (choice)
            {
                case "1":
                    AddTask();
                    break;
                case "2":
                    ShowTasks(service.SortByDueDate());
                    break;
                case "3":
                    ShowTasks(service.SortByPriority());
                    break;
                case "4":
                    UpdateStatus();
                    break;
                case "5":
                    Search();
                    break;
                case "6":
                    ShowTasks(service.GetOverdue());
                    break;
                case "7":
                    ShowTasks(service.GetUpcoming());
                    break;
                case "8":
                    ExportReport();
                    break;
                default:
                    Console.WriteLine("Unknown option.");
                    break;
            }
        }

        private void AddTask()
        {
            string title = InputHelper.ReadText("Title: ");
            string assignee = InputHelper.ReadText("Assignee: ");
            DateTime dueDate = InputHelper.ReadDate("Due date (yyyy-MM-dd): ");
            Priority priority = InputHelper.ReadEnum<Priority>("Priority");

            Task task = service.AddTask(title, dueDate, assignee, priority);
            Console.WriteLine($"Added task {task.Id}.");
        }

        private void UpdateStatus()
        {
            int id = InputHelper.ReadId("Task Id: ");
            TaskStatus status = InputHelper.ReadEnum<TaskStatus>("New status");

            bool updated = service.UpdateStatus(id, status);
            Console.WriteLine(updated ? "Status updated." : $"No task with Id {id}.");
        }

        private void Search()
        {
            string keyword = InputHelper.ReadText("Keyword: ");
            ShowTasks(service.Search(keyword));
        }

        private void ExportReport()
        {
            service.ExportReport("report.txt");
            Console.WriteLine($"Report saved to {Path.GetFullPath("report.txt")}");
        }

        private static void ShowTasks(List<Task> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            foreach (Task task in tasks)
            {
                Console.WriteLine($"{task.Id}. {task.Title} | {task.Assignee} | due {task.DueDate:yyyy-MM-dd} | {task.Priority} | {task.Status}");
            }
        }
    }
}
