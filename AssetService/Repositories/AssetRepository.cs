using AssetService.Data;
using AssetService.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetService.Repositories
{
    public class AssetRepository : IAssetRepository
    {
        private readonly AssetDbContext _context;

        public AssetRepository(AssetDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Asset>> GetAssetsAsync()
        {
            return await _context.Assets.Include(a => a.Locations).ToListAsync();
        }

        public async Task<Asset?> GetAssetByIdAsync(int id)
        {
            return await _context.Assets.Include(a => a.Locations)
                                        .FirstOrDefaultAsync(a => a.AssetID == id);
        }

        public async Task<Asset> AddAssetAsync(Asset asset)
        {
            _context.Assets.Add(asset);
            await _context.SaveChangesAsync();
            return asset;
        }

        public async Task<Asset?> UpdateAssetAsync(int id, Asset updatedAsset)
        {
            var asset = await _context.Assets.FindAsync(id);
            if (asset == null) return null;

            asset.Name = updatedAsset.Name;
            asset.Type = updatedAsset.Type;
            asset.InstallationDate = updatedAsset.InstallationDate;
            asset.Status = updatedAsset.Status;

            await _context.SaveChangesAsync();
            return asset;
        }
    }
}
