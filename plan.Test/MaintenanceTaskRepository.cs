using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using MaintenanceService.Data;
using MaintenanceService.Repositories;
using MaintenanceService.Models;
using System.Threading.Tasks;
using System.Linq;

namespace MaintenanceService.Tests.Repositories
{
    [TestFixture]
    public class MaintenanceTaskRepositoryCompleteTests
    {
        private MaintenanceDbContext _context;
        private MaintenanceTaskRepository _taskRepository;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<MaintenanceDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            _context = new MaintenanceDbContext(options);
            _taskRepository = new MaintenanceTaskRepository(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task AddTaskAsync_ShouldDirectlyInsertIntoTable()
        {
            // Arrange
            var repoTask = new MaintenanceTask { TaskID = 1, Description = "Repo Test Task", EstimatedHours = 4 };

            // Act
            var result = await _taskRepository.AddTaskAsync(repoTask);

            // Assert
            Assert.That(result.TaskID, Is.EqualTo(1));
            var rawDbCheck = await _context.MaintenanceTasks.CountAsync();
            Assert.That(rawDbCheck, Is.EqualTo(1));
        }

        [Test]
        public async Task GetAllTasksAsync_ShouldFetchEverythingFromTable()
        {
            // Arrange
            _context.MaintenanceTasks.Add(new MaintenanceTask { TaskID = 10, Description = "T1" });
            _context.MaintenanceTasks.Add(new MaintenanceTask { TaskID = 20, Description = "T2" });
            await _context.SaveChangesAsync();

            // Act
            var allTasks = await _taskRepository.GetAllTasksAsync();

            // Assert
            Assert.That(allTasks.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task DeleteTaskAsync_ShouldExecuteRemoveAndSaveChanges()
        {
            // Arrange
            var taskToRemove = new MaintenanceTask { TaskID = 55, Description = "Will Be Removed" };
            _context.MaintenanceTasks.Add(taskToRemove);
            await _context.SaveChangesAsync();

            // Act
            var deletionResult = await _taskRepository.DeleteTaskAsync(55);

            // Assert
            Assert.That(deletionResult, Is.True);
            var searchResult = await _context.MaintenanceTasks.FindAsync(55);
            Assert.That(searchResult, Is.Null);
        }
    }
}