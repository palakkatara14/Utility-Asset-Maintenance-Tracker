
using MaintenanceService.Data;
using MaintenanceService.Models;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceService.Repositories
{
    public class MaintenanceRepository : IMaintenanceRepository
    {
        private readonly MaintenanceDbContext _context;

        public MaintenanceRepository(MaintenanceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MaintenancePlan>> GetPlansAsync(int? assetId = null)
        {
            var query = _context.MaintenancePlans.Include(p => p.Tasks).AsQueryable();
            if (assetId.HasValue)
                query = query.Where(p => p.AssetID == assetId.Value);

            return await query.ToListAsync();
        }

        public async Task<MaintenancePlan?> GetPlanByIdAsync(int id)
        {
            return await _context.MaintenancePlans.Include(p => p.Tasks)
                                                  .FirstOrDefaultAsync(p => p.PlanID == id);
        }

        public async Task<MaintenancePlan> AddPlanAsync(MaintenancePlan plan)
        {
            _context.MaintenancePlans.Add(plan);
            await _context.SaveChangesAsync();
            return plan;
        }

        public async Task<MaintenancePlan?> UpdatePlanAsync(int id, MaintenancePlan updatedPlan)
        {
            var plan = await _context.MaintenancePlans.FindAsync(id);
            if (plan == null) return null;

            plan.AssetID = updatedPlan.AssetID;
            plan.Frequency = updatedPlan.Frequency;

            // Fixed: Update the Type field in the database entity
            plan.Type = updatedPlan.Type;
            plan.Name = updatedPlan.Name;

            await _context.SaveChangesAsync();
            return plan;
        }
    }
}