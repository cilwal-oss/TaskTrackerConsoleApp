using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Tests
{
    public class TaskServiceTests
    {
        [Fact]
        public void AddTask_GivesEachTaskItsOwnId()
        {
            // Arrange
            var repository = new FakeTaskRepository();
            var logger = new FakeLogger();
            var service = new TaskService(repository, logger);

            // Act
            var first = service.AddTask("Write report", DateTime.Today, "Sam", Priority.Low);
            var second = service.AddTask("Send report", DateTime.Today, "Sam", Priority.High);

            // Assert
            Assert.NotEqual(first.Id, second.Id);
        }
    }
}
