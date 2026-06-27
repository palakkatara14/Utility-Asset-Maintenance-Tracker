using AssetService.DTOs;
using AssetService.Models;
using AssetService.Repositories;
using System.Net.Http.Json;

namespace AssetService.Services
{
    public class AssetService : IAssetService
    {
        private readonly IAssetRepository _repository;
        private readonly HttpClient _httpClient;

       //httpclient is injected directly in  this constructor in service class
      
        public AssetService(IAssetRepository repository, HttpClient httpClient)
        {
            _repository = repository;
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<AssetDto>> GetAssetsAsync()
        {
            var assets = await _repository.GetAssetsAsync();
            return assets.Select(a => MapToDto(a));
        }

        public async Task<AssetDto?> GetAssetByIdAsync(int id)
        {
            var asset = await _repository.GetAssetByIdAsync(id);
            return asset == null ? null : MapToDto(asset);
        }

        public async Task<AssetDto> AddAssetAsync(Asset asset)
        {
          
            var created = await _repository.AddAssetAsync(asset);

        
            var payload = new { assetID = created.AssetID, type = created.Type };

            var response = await _httpClient.PostAsJsonAsync(
                "http://localhost:5110/api/maintenanceplans/generate-plans", 
                payload
            );

            if (!response.IsSuccessStatusCode)
            {
                // optional: log or handle failure
                Console.WriteLine($"Failed to generate maintenance plans for asset {created.AssetID}");
            }

            return MapToDto(created);
        }

        public async Task<AssetDto?> UpdateAssetAsync(int id, Asset asset)
        {
            var updated = await _repository.UpdateAssetAsync(id, asset);
            return updated == null ? null : MapToDto(updated);
        }

        private AssetDto MapToDto(Asset asset)
        {
            return new AssetDto
            {
                AssetID = asset.AssetID,
                Name = asset.Name,
                Type = asset.Type,
                InstallationDate = asset.InstallationDate,
                Status = asset.Status,
                Locations = asset.Locations?.Select(l => new LocationDto
                {
                    LocationID = l.LocationID,
                    Region = l.Region,
                    SiteCode = l.SiteCode
                }).ToList()
            };
        }
    }
}
