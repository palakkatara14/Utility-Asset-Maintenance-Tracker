using Microsoft.EntityFrameworkCore;
using TechnicianService.Models;

namespace TechnicianService.Data
{
    public class TechnicianDbContext : DbContext
    {
        public TechnicianDbContext(DbContextOptions<TechnicianDbContext> options)
            : base(options) { }

        public DbSet<Technician> Technicians { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<WorkLog> WorkLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Primary key configuration
            //look at the assignment table and set assignment id property as its primary key
            modelBuilder.Entity<Assignment>()
                .HasKey(a => a.AssignmentID);

            modelBuilder.Entity<WorkLog>()
                .HasKey(w => w.WorkLogID);

            // Relationships
            //connecting assignment to technician
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Technician)
                .WithMany(t => t.Assignments)
                .HasForeignKey(a => a.TechnicianID)
                //if technician gets deleted from the database it automatically destroys all of their assignments
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WorkLog>()
                .HasOne(w => w.Assignment)
                .WithMany()
                .HasForeignKey(w => w.AssignmentID)
                .OnDelete(DeleteBehavior.Cascade);

            // Property constraints
            //technician name is required should not longer than 100 letters
            modelBuilder.Entity<Technician>()
                .Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Technician>()
                //optional
                .Property(t => t.SkillSet)
                .HasMaxLength(200);

            modelBuilder.Entity<WorkLog>()
                .Property(w => w.Notes)
                .HasMaxLength(500);
        }
    }
}
