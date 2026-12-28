using System.Text.Json;
using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Repositories
{
    /// <summary>
    /// Stores tasks in a JSON file.
    /// </summary>
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string filePath;

        public JsonTaskRepository(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            this.filePath = filePath;
        }

        public List<Task> Load()
        {
            // No file yet (first run) means there are no tasks.
            if (!File.Exists(filePath))
            {
                return new List<Task>();
            }

            try
            {
                string json = File.ReadAllText(filePath);
                List<Task> tasks = JsonSerializer.Deserialize<List<Task>>(json) ?? new List<Task>();
                Validate(tasks);
                return tasks;
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                // Don't return an empty list here: the next Save would wipe the user's tasks.
                throw new InvalidOperationException($"Could not load tasks from {filePath}.", ex);
            }
        }

        // The file can be edited by hand, so valid JSON is not necessarily valid tasks.
        private void Validate(List<Task> tasks)
        {
            var ids = new HashSet<int>();
            foreach (Task task in tasks)
            {
                bool valid = task != null
                    && task.Id > 0
                    && ids.Add(task.Id) // false if the Id was already used
                    && !string.IsNullOrWhiteSpace(task.Title)
                    && !string.IsNullOrWhiteSpace(task.Assignee)
                    && task.DueDate != default
                    && Enum.IsDefined(task.Priority)
                    && Enum.IsDefined(task.Status);

                if (!valid)
                {
                    throw new InvalidOperationException($"Invalid task data in {filePath}.");
                }
            }
        }

        public void Save(List<Task> tasks)
        {
            // Indented so a person can read the file.
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(tasks, options);

            try
            {
                // Write a temporary file first, so a crash mid-write can't damage the real one.
                string tempPath = filePath + ".tmp";
                File.WriteAllText(tempPath, json);
                File.Move(tempPath, filePath, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new InvalidOperationException($"Could not save tasks to {filePath}.", ex);
            }
        }
    }
}