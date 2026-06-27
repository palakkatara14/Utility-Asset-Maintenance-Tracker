using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using MaintenanceService.Data;
using MaintenanceService.Repositories;
using MaintenanceService.Services;
using MaintenanceService.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace MaintenanceService.Tests.Services
{
    [TestFixture]
    public class MaintenanceServiceTests
    {
        private MaintenanceDbContext _context;
        private MaintenanceRepository _repository;
        private MaintenanceService.Services.MaintenanceService _service;

        [SetUp]
        public void Setup()
        {
            // Har test case ke liye ek fresh, clean temporary database banega
            var options = new DbContextOptionsBuilder<MaintenanceDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            _context = new MaintenanceDbContext(options);
            _repository = new MaintenanceRepository(_context);
            _service = new MaintenanceService.Services.MaintenanceService(_repository, _context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task AddPlanAsync_ShouldInsertInDb_AndReturnCorrectDto()
        {
            // Arrange
            var plan = new MaintenancePlan
            {
                PlanID = 10,
                Name = "Weekly Inspection",
                AssetID = 5,
                Frequency = "Weekly",
                Type = "Preventive"
            };

            // Act
            var result = await _service.AddPlanAsync(plan);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.PlanID, Is.EqualTo(10));
            Assert.That(result.Name, Is.EqualTo("Weekly Inspection"));

            // Verification: Direct database mein data check karna bina mock ke
            var dbPlan = await _context.MaintenancePlans.FindAsync(10);
            Assert.That(dbPlan, Is.Not.Null);
        }

        [Test]
        public async Task GetPlansAsync_ShouldReturnAllPlansWithMappedTasks()
        {
            // Arrange (Database mein directly dummy data save karna)
            var plan = new MaintenancePlan
            {
                PlanID = 1,
                Name = "Plan A",
                AssetID = 100,
                Tasks = new List<MaintenanceTask>
                {
                    new MaintenanceTask { TaskID = 1, Description = "Task 1", EstimatedHours = 2 }
                }
            };
            _context.MaintenancePlans.Add(plan);
            await _context.SaveChangesAsync();

            // Act
            var result = await _service.GetPlansAsync(100);

            // Assert
            Assert.That(result, Is.Not.Null);
            var resultList = result.ToList();
            Assert.That(resultList.Count, Is.EqualTo(1));
            Assert.That(resultList[0].Tasks.Count, Is.EqualTo(1));
            Assert.That(resultList[0].Tasks[0].Description, Is.EqualTo("Task 1"));
        }

        [Test]
        public async Task UpdatePlanAsync_WhenPlanExists_ShouldModifyAndReturnUpdatedDto()
        {
            // Arrange
            var plan = new MaintenancePlan { PlanID = 2, Name = "Old Name", AssetID = 1 };
            _context.MaintenancePlans.Add(plan);
            await _context.SaveChangesAsync();

            var updatedInfo = new MaintenancePlan { Name = "New Name", AssetID = 2, Frequency = "Monthly", Type = "Corrective" };

            // Act
            var result = await _service.UpdatePlanAsync(2, updatedInfo);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("New Name"));

            var dbPlan = await _context.MaintenancePlans.FindAsync(2);
            Assert.That(dbPlan.Name, Is.EqualTo("New Name"));
        }
    }

    [TestFixture]
    public class MaintenanceTaskServiceTests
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
        public async Task GetAllTasksAsync_ShouldReturnDataFromRepository()
        {
            // Arrange
            _context.MaintenanceTasks.AddRange(
                new MaintenanceTask { TaskID = 1, Description = "Check Battery" },
                new MaintenanceTask { TaskID = 2, Description = "Clean Filter" }
            );
            await _context.SaveChangesAsync();

            // Act
            var result = await _taskService.GetAllTasksAsync();

            // Assert
            Assert.That(result.Count(), Is.EqualTo(2));
        }
    }
}