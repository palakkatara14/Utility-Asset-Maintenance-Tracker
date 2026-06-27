



using Microsoft.EntityFrameworkCore;
using MaintenanceService.Models;

namespace MaintenanceService.Data  
{
    public class MaintenanceDbContext : DbContext
    {
        public MaintenanceDbContext(DbContextOptions<MaintenanceDbContext> options)
            : base(options) { }

        public DbSet<MaintenancePlan> MaintenancePlans { get; set; }
        public DbSet<MaintenanceTask> MaintenanceTasks { get; set; }

       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<MaintenancePlan>()
                .HasMany(p => p.Tasks)
                .WithOne(t => t.MaintenancePlan)
                .HasForeignKey(t => t.PlanID);
        }
    }
}
