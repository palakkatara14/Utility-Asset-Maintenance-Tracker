using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using MaintenanceService.Data;
using MaintenanceService.Repositories;
using MaintenanceService.Services;
using MaintenanceService.Models;
using System.Threading.Tasks;
using System.Linq;

namespace MaintenanceService.Tests.Services
{
    [TestFixture]
    public class MaintenanceTaskServiceCompleteTests
    {
        private MaintenanceDbContext _context;
        private MaintenanceTaskRepository _taskRepository;
        private MaintenanceTaskService _taskService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<MaintenanceDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            _context = new MaintenanceDbContext(options);
            _taskRepository = new MaintenanceTaskRepository(_context);
            _taskService = new MaintenanceTaskService(_taskRepository);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task AddTaskAsync_ShouldSaveTaskAndReturnMappedDto()
        {
            // Arrange
            var inputTask = new MaintenanceTask
            {
                TaskID = 101,
                Description = "Replace Air Filter",
                EstimatedHours = 1
            };

            // Act
            var result = await _taskService.AddTaskAsync(inputTask);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.TaskID, Is.EqualTo(101));
            Assert.That(result.Description, Is.EqualTo("Replace Air Filter"));
            Assert.That(result.EstimatedHours, Is.EqualTo(1));

            // Verify in actual InMemory DB
            var dbTask = await _context.MaintenanceTasks.FindAsync(101);
            Assert.That(dbTask, Is.Not.Null);
        }

        [Test]
        public async Task GetAllTasksAsync_ShouldReturnAllTasksMappedToDto()
        {
            // Arrange
            _context.MaintenanceTasks.AddRange(
                new MaintenanceTask { TaskID = 201, Description = "Task A", EstimatedHours = 1 },
                new MaintenanceTask { TaskID = 202, Description = "Task B", EstimatedHours = 2 }
            );
            await _context.SaveChangesAsync();

            // Act
            var result = await _taskService.GetAllTasksAsync();
            var resultList = result.ToList();

            // Assert
            Assert.That(resultList.Count, Is.EqualTo(2));
            Assert.That(resultList.Any(t => t.TaskID == 201 && t.Description == "Task A"), Is.True);
            Assert.That(resultList.Any(t => t.TaskID == 202 && t.Description == "Task B"), Is.True);
        }

        [Test]
        public async Task DeleteTaskAsync_WhenTaskExists_ShouldReturnTrueAndRemoveIt()
        {
            // Arrange
            var task = new MaintenanceTask { TaskID = 301, Description = "Temporary Task" };
            _context.MaintenanceTasks.Add(task);
            await _context.SaveChangesAsync();

            // Act
            var isDeleted = await _taskService.DeleteTaskAsync(301);

            // Assert
            Assert.That(isDeleted, Is.True);

            var dbTask = await _context.MaintenanceTasks.FindAsync(301);
            Assert.That(dbTask, Is.Null); // Database se sach me delete hua ya nahi
        }

        [Test]
        public async Task DeleteTaskAsync_WhenTaskDoesNotExist_ShouldReturnFalse()
        {
            // Act
            var isDeleted = await _taskService.DeleteTaskAsync(9999); // Invalid ID

            // Assert
            Assert.That(isDeleted, Is.False);
        }
    }
}