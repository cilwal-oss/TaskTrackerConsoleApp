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
            throw new NotImplementedException();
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