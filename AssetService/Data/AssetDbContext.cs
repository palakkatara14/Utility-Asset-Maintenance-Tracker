using Microsoft.EntityFrameworkCore;
using AssetService.Models;

namespace AssetService.Data
{
    public class AssetDbContext : DbContext
    {
        public AssetDbContext(DbContextOptions<AssetDbContext> options) : base(options) { }

        public DbSet<Asset> Assets { get; set; }
        public DbSet<Location> Locations { get; set; }
    }
}
