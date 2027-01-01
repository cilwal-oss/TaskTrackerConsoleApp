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

        [Fact]
        public void UpdateStatus_ChangesTheTaskStatus()
        {
            // Arrange
            var repository = new FakeTaskRepository();
            var logger = new FakeLogger();
            var service = new TaskService(repository, logger);
            var task = service.AddTask("Write report", DateTime.Today, "Sam", Priority.Low);

            // Act
            bool updated = service.UpdateStatus(task.Id, TaskStatus.Done);

            // Assert
            Assert.True(updated);
            Assert.Equal(TaskStatus.Done, repository.Load()[0].Status);
        }
    }
}
