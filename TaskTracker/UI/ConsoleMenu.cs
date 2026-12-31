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
            Console.WriteLine("0. Exit");
        }

        private void Handle(string choice)
        {
            switch (choice)
            {
                default:
                    Console.WriteLine("Unknown option.");
                    break;
            }
        }
    }
}
