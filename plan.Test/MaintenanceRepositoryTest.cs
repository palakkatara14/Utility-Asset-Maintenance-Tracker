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
    public class MaintenanceRepositoryTests
    {
        private MaintenanceDbContext _context;
        private MaintenanceRepository _repository;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<MaintenanceDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            _context = new MaintenanceDbContext(options);
            _repository = new MaintenanceRepository(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetPlanByIdAsync_ShouldReturnPlanWithIncludedTasks()
        {
            // Arrange
            var plan = new MaintenancePlan
            {
                PlanID = 5,
                Name = "Major Service",
                Tasks = new List<MaintenanceTask> { new MaintenanceTask { TaskID = 10, Description = "Engine Check" } }
            };
            _context.MaintenancePlans.Add(plan);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetPlanByIdAsync(5);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Tasks, Is.Not.Null);
            Assert.That(result.Tasks.First().Description, Is.EqualTo("Engine Check"));
        }

        [Test]
        public async Task UpdatePlanAsync_ShouldSuccessfullyUpdateFields()
        {
            // Arrange
            var originalPlan = new MaintenancePlan { PlanID = 1, Name = "Plan A", Type = "Type A", AssetID = 10 };
            _context.MaintenancePlans.Add(originalPlan);
            await _context.SaveChangesAsync();

            var newDetails = new MaintenancePlan { Name = "Plan B", Type = "Type B", AssetID = 20, Frequency = "Daily" };

            // Act
            var result = await _repository.UpdatePlanAsync(1, newDetails);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("Plan B"));
            Assert.That(result.Type, Is.EqualTo("Type B"));
        }
    }

    [TestFixture]
    public class MaintenanceTaskRepositoryTests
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
        public async Task DeleteTaskAsync_WhenIdInvalid_ShouldReturnFalse()
        {
            // Act
            var result = await _taskRepository.DeleteTaskAsync(999); // 999 id exist nahi karti

            // Assert
            Assert.That(result, Is.False);
        }
    }
}