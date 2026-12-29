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
    }
}
