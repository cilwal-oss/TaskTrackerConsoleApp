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
            this.filePath = filePath;
        }

        public List<Task> Load()
        {
            // No file yet (first run) means there are no tasks.
            if (!File.Exists(filePath))
            {
                return new List<Task>();
            }

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Task>>(json) ?? new List<Task>();
        }

        public void Save(List<Task> tasks)
        {
            // Indented so a person can read the file.
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(tasks, options);
            File.WriteAllText(filePath, json);
        }
    }
}