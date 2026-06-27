using NUnit.Framework;
using Moq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using AssetService.DTOs;
using AssetService.Models;
using AssetService.Repositories;
using AssetService.Services;

namespace Utility.Tests
{
    [TestFixture]
    public class AssetServiceTests
    {
        private Mock<IAssetRepository> _repositoryMock;
        private HttpClient _httpClient;
        private AssetService.Services.AssetService _service;

        [SetUp]
        public void Setup()
        {
            _repositoryMock = new Mock<IAssetRepository>();
            _httpClient = new HttpClient(new FakeHttpMessageHandler());
            _service = new AssetService.Services.AssetService(_repositoryMock.Object, _httpClient);
        }

        [TearDown]
        public void Teardown()
        {
            _httpClient.Dispose();
        }

        [Test]
        public async Task GetAssetsAsync_Positive()
        {
            var assets = new List<Asset>
            {
                new Asset { AssetID = 1, Name = "Pump", Type = "Mechanical" }
            };
            _repositoryMock.Setup(r => r.GetAssetsAsync()).ReturnsAsync(assets);

            var result = await _service.GetAssetsAsync();

            Assert.That(result.Count(), Is.EqualTo(1));
            Assert.That(result.First().Name, Is.EqualTo("Pump"));
        }

        [Test]
        public async Task GetAssetByIdAsync_Positive()
        {
            var asset = new Asset { AssetID = 2, Name = "Motor", Type = "Electrical" };
            _repositoryMock.Setup(r => r.GetAssetByIdAsync(2)).ReturnsAsync(asset);

            var result = await _service.GetAssetByIdAsync(2);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("Motor"));
        }

        [Test]
        public async Task GetAssetByIdAsync_Negative()
        {
            _repositoryMock.Setup(r => r.GetAssetByIdAsync(999)).ReturnsAsync((Asset?)null);

            var result = await _service.GetAssetByIdAsync(999);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task AddAssetAsync_Positive()
        {
            var asset = new Asset { AssetID = 3, Name = "Compressor", Type = "Mechanical" };
            _repositoryMock.Setup(r => r.AddAssetAsync(asset)).ReturnsAsync(asset);

            var result = await _service.AddAssetAsync(asset);

            Assert.That(result.AssetID, Is.EqualTo(3));
            Assert.That(result.Name, Is.EqualTo("Compressor"));
        }

        [Test]
        public async Task UpdateAssetAsync_Positive()
        {
            var asset = new Asset { AssetID = 4, Name = "Old", Type = "Electrical" };
            _repositoryMock.Setup(r => r.UpdateAssetAsync(4, asset)).ReturnsAsync(asset);

            var result = await _service.UpdateAssetAsync(4, asset);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.AssetID, Is.EqualTo(4));
        }

        [Test]
        public async Task UpdateAssetAsync_Negative()
        {
            var asset = new Asset { AssetID = 999, Name = "Ghost", Type = "Unknown" };
            _repositoryMock.Setup(r => r.UpdateAssetAsync(999, asset)).ReturnsAsync((Asset?)null);

            var result = await _service.UpdateAssetAsync(999, asset);

            Assert.That(result, Is.Null);
        }
    }

    // Fake Http Handler to simulate external API call
    public class FakeHttpMessageHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { success = true })
            });
        }
    }
}
