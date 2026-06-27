using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TechnicianService.Data;
using TechnicianService.DTOs;
using System;
using System.Linq;

// Alias to avoid namespace conflict
using TechService = TechnicianService.Services.TechnicianService;

namespace TechnicianService.Test
{
    [TestFixture]
    public class TechnicianServiceTests
    {
        private TechnicianDbContext _dbContext;
        private TechService _service;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<TechnicianDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new TechnicianDbContext(options);

            // FIXED HERE
            _service = new TechService(_dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task AddAsync_ShouldSaveTechnician()
        {
            var dto = new TechnicianDto
            {
                Name = "Palak",
                SkillSet = "Electrical"
            };

            var result = await _service.AddAsync(dto);

            Assert.That(result.TechnicianID, Is.GreaterThan(0));
            Assert.That(result.Name, Is.EqualTo("Palak"));
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnTechnicians()
        {
            _dbContext.Technicians.Add(new Models.Technician
            {
                Name = "Ravi",
                SkillSet = "Mechanical"
            });

            await _dbContext.SaveChangesAsync();

            var result = await _service.GetAllAsync();

            Assert.That(result.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnTechnician()
        {
            var tech = new Models.Technician
            {
                Name = "Amit",
                SkillSet = "Civil"
            };

            _dbContext.Technicians.Add(tech);
            await _dbContext.SaveChangesAsync();

            var result = await _service.GetByIdAsync(tech.TechnicianID);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("Amit"));
        }

        [Test]
        public async Task DeleteAsync_ShouldRemoveTechnician()
        {
            var tech = new Models.Technician
            {
                Name = "Delete",
                SkillSet = "Test"
            };

            _dbContext.Technicians.Add(tech);
            await _dbContext.SaveChangesAsync();

            await _service.DeleteAsync(tech.TechnicianID);

            var result = await _dbContext.Technicians.FindAsync(tech.TechnicianID);

            Assert.That(result, Is.Null);
        }
    }
}
