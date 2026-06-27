using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TechnicianService.Data;
using TechnicianService.Models;
using TechnicianService.Services;
using TechnicianService.DTOs;
using System;
using System.Linq;

namespace TechnicianService.Test
{
    [TestFixture]
    public class WorkLogServiceTests
    {
        private TechnicianDbContext _dbContext;
        private WorkLogService _service;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<TechnicianDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new TechnicianDbContext(options);
            _service = new WorkLogService(_dbContext);
        }

        [TearDown]
        public void TearDown() => _dbContext.Dispose();

        //  ADD SUCCESS
        [Test]
        public async Task AddAsync_ShouldSaveWorkLog()
        {
            var dto = new WorkLogDto
            {
                AssignmentID = 1,
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1),
                Notes = "Test WorkLog"   // REQUIRED FIELD FIX
            };

            var result = await _service.AddAsync(dto);

            Assert.That(result.WorkLogID, Is.GreaterThan(0));
            Assert.That(result.AssignmentID, Is.EqualTo(1));
        }

        // DUPLICATE CHECK
        [Test]
        public void AddAsync_ShouldThrow_WhenDuplicateAssignment()
        {
            var dto = new WorkLogDto
            {
                AssignmentID = 1,
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1),
                Notes = "Duplicate Test"   //  REQUIRED
            };

            _service.AddAsync(dto).Wait();

            Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _service.AddAsync(dto));
        }

        // GET ALL
        [Test]
        public async Task GetAllAsync_ShouldReturnLogs()
        {
            _dbContext.WorkLogs.Add(new WorkLog
            {
                AssignmentID = 2,
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1),
                Notes = "Sample Log"   // ✅ REQUIRED
            });

            await _dbContext.SaveChangesAsync();

            var result = await _service.GetAllAsync();

            Assert.That(result.Count(), Is.EqualTo(1));
        }

        // DELETE
        [Test]
        public async Task DeleteAsync_ShouldRemoveLog()
        {
            var log = new WorkLog
            {
                AssignmentID = 3,
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1),
                Notes = "Delete Test"   // REQUIRED
            };

            _dbContext.WorkLogs.Add(log);
            await _dbContext.SaveChangesAsync();

            await _service.DeleteAsync(log.WorkLogID);

            var result = await _dbContext.WorkLogs.FindAsync(log.WorkLogID);

            Assert.That(result, Is.Null);
        }
    }
}