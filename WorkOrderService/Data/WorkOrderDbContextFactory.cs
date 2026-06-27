using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WorkOrderService.Data
{
    public class WorkOrderDbContextFactory : IDesignTimeDbContextFactory<WorkOrderDbContext>
    {
        public WorkOrderDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<WorkOrderDbContext>();
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=WorkOrderDB;Trusted_Connection=True;TrustServerCertificate=True;");

            return new WorkOrderDbContext(optionsBuilder.Options);
        }
    }
}
