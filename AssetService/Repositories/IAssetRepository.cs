using AssetService.Models;

namespace AssetService.Repositories
{
    public interface IAssetRepository
    {
        Task<IEnumerable<Asset>> GetAssetsAsync();
        Task<Asset?> GetAssetByIdAsync(int id);
        Task<Asset> AddAssetAsync(Asset asset);
        Task<Asset?> UpdateAssetAsync(int id, Asset updatedAsset);
    }
}
