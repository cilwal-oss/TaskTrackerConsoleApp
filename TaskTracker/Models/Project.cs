namespace TaskTracker.Models
{
    /// <summary>
    /// A named group of tasks.
    /// </summary>
    public class Project
    {
        // Identifies the project. No setter, so it can't change after creation.
        public int Id { get; }

        // Name shown to the user.
        public string Name { get; set; }

        // Tasks belonging to this project. The list itself can't be replaced,
        // but tasks can still be added to or removed from it.
        public List<Task> Tasks { get; } = new List<Task>();

        /// <summary>
        /// Creates a new project with no tasks.
        /// </summary>
        public Project(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}