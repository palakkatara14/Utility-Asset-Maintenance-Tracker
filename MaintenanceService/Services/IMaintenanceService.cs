
using MaintenanceService.DTOs;
using MaintenanceService.Models;

namespace MaintenanceService.Services
{
    public interface IMaintenanceService
    {
        Task<IEnumerable<MaintenancePlanDto>> GetPlansAsync(int? assetId = null);
        Task<MaintenancePlanDto?> GetPlanByIdAsync(int id);
        Task<MaintenancePlanDto> AddPlanAsync(MaintenancePlan plan);
        Task<MaintenancePlanDto?> UpdatePlanAsync(int id, MaintenancePlan plan);

        // FIXED: Yahan string assetName parameter ko add kiya hai
        Task ExecuteGeneratePlansStoredProcedureAsync(int assetId, string assetType, string assetName);
    }

    public interface IMaintenanceTaskService
    {
     
        Task<IEnumerable<TaskDto>> GetAllTasksAsync();
        Task<TaskDto> AddTaskAsync(MaintenanceTask task);
   
        Task<bool> DeleteTaskAsync(int taskId);
    }
}