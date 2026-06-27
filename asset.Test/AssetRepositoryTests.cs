using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using AssetService.Data;
using AssetService.Models;
using AssetService.Repositories;

namespace Utility.Tests
{
    [TestFixture]
    public class AssetRepositoryTests
    {
        private AssetDbContext _context;
        private AssetRepository _repository;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AssetDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new AssetDbContext(options);
            _repository = new AssetRepository(_context);
        }

        [TearDown]
        public void Teardown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Test]
        public async Task GetAssetsAsync_Positive()
        {
            _context.Assets.Add(new Asset { AssetID = 1, Name = "Pump", Type = "Mechanical" });
            await _context.SaveChangesAsync();

            var result = await _repository.GetAssetsAsync();

            Assert.That(result.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetAssetByIdAsync_Positive()
        {
            _context.Assets.Add(new Asset { AssetID = 2, Name = "Motor", Type = "Electrical" });
            await _context.SaveChangesAsync();

            var result = await _repository.GetAssetByIdAsync(2);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("Motor"));
        }

        [Test]
        public async Task GetAssetByIdAsync_Negative()
        {
            var result = await _repository.GetAssetByIdAsync(999);
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task AddAssetAsync_Positive()
        {
            var asset = new Asset { AssetID = 3, Name = "Compressor", Type = "Mechanical" };

            var result = await _repository.AddAssetAsync(asset);

            Assert.That(result.AssetID, Is.EqualTo(3));
            Assert.That(_context.Assets.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task UpdateAssetAsync_Positive()
        {
            var asset = new Asset { AssetID = 4, Name = "Old", Type = "Electrical" };
            _context.Assets.Add(asset);
            await _context.SaveChangesAsync();

            var updated = new Asset { Name = "New", Type = "Mechanical" };
            var result = await _repository.UpdateAssetAsync(4, updated);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("New"));
        }

        [Test]
        public async Task UpdateAssetAsync_Negative()
        {
            var updated = new Asset { Name = "Ghost", Type = "Unknown" };
            var result = await _repository.UpdateAssetAsync(999, updated);

            Assert.That(result, Is.Null);
        }
    }
}
