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

        [Fact]
        public void Search_FindsOnlyMatchingTasks()
        {
            // Arrange
            var repository = new FakeTaskRepository();
            var logger = new FakeLogger();
            var service = new TaskService(repository, logger);
            service.AddTask("Write report", DateTime.Today, "Sam", Priority.Low);
            service.AddTask("Book a room", DateTime.Today, "Alex", Priority.High);

            // Act (different case on purpose: search ignores it)
            var matches = service.Search("REPORT");

            // Assert
            var match = Assert.Single(matches);
            Assert.Equal("Write report", match.Title);
        }

        [Fact]
        public void SortByPriority_KeepsOrderForEqualPriorities()
        {
            // Arrange
            var repository = new FakeTaskRepository();
            var logger = new FakeLogger();
            var service = new TaskService(repository, logger);
            service.AddTask("First", DateTime.Today, "Sam", Priority.High);
            service.AddTask("Second", DateTime.Today, "Sam", Priority.High);

            // Act
            var result = service.SortByPriority();

            // Assert
            Assert.Equal("First", result[0].Title);
        }

        [Fact]
        public void GetOverdue_ReturnsOnlyPastDueTasks()
        {
            // Arrange
            var repository = new FakeTaskRepository();
            var logger = new FakeLogger();
            var service = new TaskService(repository, logger);
            service.AddTask("Late", DateTime.Today.AddDays(-1), "Sam", Priority.Low);
            service.AddTask("Due today", DateTime.Today, "Sam", Priority.Low);

            // Act
            var overdue = service.GetOverdue();

            // Assert
            var task = Assert.Single(overdue);
            Assert.Equal("Late", task.Title);
        }
    }
}
