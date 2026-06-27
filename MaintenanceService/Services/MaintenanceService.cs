using MaintenanceService.Data;
using MaintenanceService.DTOs;
using MaintenanceService.Models;
using MaintenanceService.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceService.Services
{
    public class MaintenanceService : IMaintenanceService
    {
        private readonly IMaintenanceRepository _repository;
        private readonly MaintenanceDbContext _context;

        public MaintenanceService(IMaintenanceRepository repository, MaintenanceDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<IEnumerable<MaintenancePlanDto>> GetPlansAsync(int? assetId = null)
        {
            var plans = await _repository.GetPlansAsync(assetId);
            return plans.Select(MapToPlanDto);
        }

        public async Task<MaintenancePlanDto?> GetPlanByIdAsync(int id)
        {
            var plan = await _repository.GetPlanByIdAsync(id);
            return plan == null ? null : MapToPlanDto(plan);
        }

        public async Task<MaintenancePlanDto> AddPlanAsync(MaintenancePlan plan)
        {
            var created = await _repository.AddPlanAsync(plan);
            return MapToPlanDto(created);
        }

        public async Task<MaintenancePlanDto?> UpdatePlanAsync(int id, MaintenancePlan plan)
        {
            var updated = await _repository.UpdatePlanAsync(id, plan);
            return updated == null ? null : MapToPlanDto(updated);
        }

        // FIXED: Interface aur dynamic SQL mapping ke sath sync kiya hai
        public async Task ExecuteGeneratePlansStoredProcedureAsync(int assetId, string assetType, string assetName)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC CreateMaintenancePlansForAsset @AssetID = {0}, @AssetType = {1}, @AssetName = {2}",
                assetId, assetType, assetName);
        }

        private MaintenancePlanDto MapToPlanDto(MaintenancePlan plan)
        {
            return new MaintenancePlanDto
            {
                PlanID = plan.PlanID,
                AssetID = plan.AssetID,
                Frequency = plan.Frequency,
                Name = plan.Name,
                Type = plan.Type,

                Tasks = plan.Tasks?.Select(t => new TaskDto
                {
                    TaskID = t.TaskID,
                    Description = t.Description,
                    EstimatedHours = t.EstimatedHours
                }).ToList() ?? new List<TaskDto>()
            };
        }
    }
}