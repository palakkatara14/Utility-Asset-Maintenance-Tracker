/*using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WorkOrderService.Data;
using WorkOrderService.Models;
using WorkOrderService.Repositories;

namespace Workorders.Test
{
    [TestFixture]
    public class WorkOrderRepositoryTests
    {
        private WorkOrderDbContext _dbContext;
        private WorkOrderRepository _repository;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<WorkOrderDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // 👈 unique DB per test
                .Options;

            _dbContext = new WorkOrderDbContext(options);
            _repository = new WorkOrderRepository(_dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task AddWorkOrderAsync_ShouldSaveWorkOrder()
        {
            var workOrder = new WorkOrder { WorkOrderID = 1, Status = "Pending" };

            var result = await _repository.AddWorkOrderAsync(workOrder);

            Assert.That(result.WorkOrderID, Is.EqualTo(1));
            Assert.That(result.Status, Is.EqualTo("Pending"));
        }

        [Test]
        public async Task GetWorkOrderByIdAsync_ShouldReturnCorrectWorkOrder()
        {
            var workOrder = new WorkOrder { WorkOrderID = 2, Status = "Completed" };
            _dbContext.WorkOrders.Add(workOrder);
            await _dbContext.SaveChangesAsync();

            var result = await _repository.GetWorkOrderByIdAsync(2);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo("Completed"));
        }

        [Test]
        public async Task UpdateWorkOrderStatusAsync_ShouldChangeStatus()
        {
            var workOrder = new WorkOrder { WorkOrderID = 3, Status = "Pending" };
            _dbContext.WorkOrders.Add(workOrder);
            await _dbContext.SaveChangesAsync();

            await _repository.UpdateWorkOrderStatusAsync(3, "In Progress");

            var updated = await _repository.GetWorkOrderByIdAsync(3);
            Assert.That(updated.Status, Is.EqualTo("In Progress"));
        }
    }
}
*/

using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WorkOrderService.Data;
using WorkOrderService.Models;
using WorkOrderService.Repositories;
using System.Linq;

namespace Workorders.Test
{
    [TestFixture]
    public class WorkOrderRepositoryTests
    {
        private WorkOrderDbContext _dbContext;
        private WorkOrderRepository _repository;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<WorkOrderDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique DB per test
                .Options;

            _dbContext = new WorkOrderDbContext(options);
            _repository = new WorkOrderRepository(_dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task AddWorkOrderAsync_ShouldSaveWorkOrder()
        {
            var workOrder = new WorkOrder { WorkOrderID = 1, Status = "Pending" };

            var result = await _repository.AddWorkOrderAsync(workOrder);

            Assert.That(result.WorkOrderID, Is.EqualTo(1));
            Assert.That(result.Status, Is.EqualTo("Pending"));
        }

        [Test]
        public async Task GetWorkOrderByIdAsync_ShouldReturnCorrectWorkOrder()
        {
            var workOrder = new WorkOrder { WorkOrderID = 2, Status = "Completed" };
            _dbContext.WorkOrders.Add(workOrder);
            await _dbContext.SaveChangesAsync();

            var result = await _repository.GetWorkOrderByIdAsync(2);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo("Completed"));
        }

        [Test]
        public async Task GetWorkOrdersAsync_ShouldReturnAllWorkOrders()
        {
            _dbContext.WorkOrders.Add(new WorkOrder { WorkOrderID = 3, Status = "Pending" });
            _dbContext.WorkOrders.Add(new WorkOrder { WorkOrderID = 4, Status = "In Progress" });
            await _dbContext.SaveChangesAsync();

            var result = await _repository.GetWorkOrdersAsync();

            Assert.That(result.Count(), Is.EqualTo(2));
            Assert.That(result.Any(w => w.Status == "Pending"));
            Assert.That(result.Any(w => w.Status == "In Progress"));
        }

        [Test]
        public async Task UpdateWorkOrderStatusAsync_ShouldChangeStatus()
        {
            var workOrder = new WorkOrder { WorkOrderID = 5, Status = "Pending" };
            _dbContext.WorkOrders.Add(workOrder);
            await _dbContext.SaveChangesAsync();

            await _repository.UpdateWorkOrderStatusAsync(5, "In Progress");

            var updated = await _repository.GetWorkOrderByIdAsync(5);
            Assert.That(updated.Status, Is.EqualTo("In Progress"));
        }
    }
}
