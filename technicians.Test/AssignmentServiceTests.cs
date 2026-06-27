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
    public class AssignmentServiceTests
    {
        private TechnicianDbContext _dbContext;
        private AssignmentService _service;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<TechnicianDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new TechnicianDbContext(options);
            _service = new AssignmentService(_dbContext);
        }

        [TearDown]
        public void TearDown() => _dbContext.Dispose();

        
        [Test]
        public async Task AddAsync_ShouldSaveAssignment()
        {
            var tech = new Technician { Name = "Palak", SkillSet = "Electrical" };
            _dbContext.Technicians.Add(tech);
            await _dbContext.SaveChangesAsync();

            var dto = new AssignmentDto
            {
                WorkOrderID = 1,
                TechnicianID = tech.TechnicianID
            };

            var result = await _service.AddAsync(dto);

            Assert.That(result.AssignmentID, Is.GreaterThan(0));
            Assert.That(result.TechnicianID, Is.EqualTo(tech.TechnicianID));
        }

        // GET ALL
        [Test]
        public async Task GetAllAsync_ShouldReturnAssignments()
        {
            var tech = new Technician { Name = "Ravi", SkillSet = "Mechanical" };
            _dbContext.Technicians.Add(tech);
            await _dbContext.SaveChangesAsync();

            _dbContext.Assignments.Add(new Assignment
            {
                WorkOrderID = 2,
                TechnicianID = tech.TechnicianID
            });

            await _dbContext.SaveChangesAsync();

            var result = await _service.GetAllAsync();

            Assert.That(result.Count(), Is.EqualTo(1));
            Assert.That(result.First().Technician.Name, Is.EqualTo("Ravi"));
        }

        //GET BY ID (SUCCESS)
        [Test]
        public async Task GetByIdAsync_ShouldReturnAssignment()
        {
            var tech = new Technician { Name = "Amit", SkillSet = "Civil" };
            _dbContext.Technicians.Add(tech);
            await _dbContext.SaveChangesAsync();

            var assignment = new Assignment
            {
                WorkOrderID = 3,
                TechnicianID = tech.TechnicianID
            };

            _dbContext.Assignments.Add(assignment);
            await _dbContext.SaveChangesAsync();

            var result = await _service.GetByIdAsync(assignment.AssignmentID);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.WorkOrderID, Is.EqualTo(3));
            Assert.That(result.Technician.Name, Is.EqualTo("Amit"));
        }

        // GET BY ID (NOT FOUND)
        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            var result = await _service.GetByIdAsync(999);

            Assert.That(result, Is.Null);
        }

        //  GET BY TECHNICIAN
        [Test]
        public async Task GetByTechnicianAsync_ShouldReturnAssignments()
        {
            var tech = new Technician { Name = "Suresh", SkillSet = "HVAC" };
            _dbContext.Technicians.Add(tech);
            await _dbContext.SaveChangesAsync();

            _dbContext.Assignments.Add(new Assignment
            {
                WorkOrderID = 5,
                TechnicianID = tech.TechnicianID
            });

            await _dbContext.SaveChangesAsync();

            var result = await _service.GetByTechnicianAsync(tech.TechnicianID);

            Assert.That(result.Count(), Is.EqualTo(1));
            Assert.That(result.First().TechnicianID, Is.EqualTo(tech.TechnicianID));
        }

        // DELETE
        [Test]
        public async Task DeleteAsync_ShouldRemoveAssignment()
        {
            var tech = new Technician { Name = "DeleteTech", SkillSet = "Plumbing" };
            _dbContext.Technicians.Add(tech);
            await _dbContext.SaveChangesAsync();

            var assignment = new Assignment
            {
                WorkOrderID = 4,
                TechnicianID = tech.TechnicianID
            };

            _dbContext.Assignments.Add(assignment);
            await _dbContext.SaveChangesAsync();

            await _service.DeleteAsync(assignment.AssignmentID);

            var result = await _dbContext.Assignments.FindAsync(assignment.AssignmentID);

            Assert.That(result, Is.Null);
        }
    }
}