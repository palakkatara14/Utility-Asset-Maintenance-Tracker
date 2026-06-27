
using Microsoft.EntityFrameworkCore;
using WorkOrderService.Models;

namespace WorkOrderService.Data
{
    public class WorkOrderDbContext : DbContext
    {
        public WorkOrderDbContext(DbContextOptions<WorkOrderDbContext> options)
            : base(options) { }

        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Technician> Technicians { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WorkOrder>()
                .HasMany(w => w.Assignments)
                .WithOne(a => a.WorkOrder)
                .HasForeignKey(a => a.WorkOrderID);

            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Technician)
                .WithMany()
                .HasForeignKey(a => a.TechnicianID);

            // TechnicianID is set explicitly when syncing from TechnicianService
            modelBuilder.Entity<Technician>()
                .Property(t => t.TechnicianID)
                .ValueGeneratedNever();
        }
    }
}
