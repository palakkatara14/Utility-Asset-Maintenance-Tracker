using AssetService.DTOs;
using AssetService.Models;

namespace AssetService.Services
{
    public interface IAssetService
    {
        Task<IEnumerable<AssetDto>> GetAssetsAsync();
        Task<AssetDto?> GetAssetByIdAsync(int id);
        Task<AssetDto> AddAssetAsync(Asset asset);
        Task<AssetDto?> UpdateAssetAsync(int id, Asset asset);
    }
}
