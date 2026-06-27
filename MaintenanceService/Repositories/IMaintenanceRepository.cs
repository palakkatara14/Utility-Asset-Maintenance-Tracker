

using MaintenanceService.Models;

namespace MaintenanceService.Repositories
{
    public interface IMaintenanceRepository
    {
        Task<IEnumerable<MaintenancePlan>> GetPlansAsync(int? assetId = null);
        Task<MaintenancePlan?> GetPlanByIdAsync(int id);
        Task<MaintenancePlan> AddPlanAsync(MaintenancePlan plan);
        Task<MaintenancePlan?> UpdatePlanAsync(int id, MaintenancePlan updatedPlan);
    }

    public interface IMaintenanceTaskRepository
    {
        //Task<IEnumerable<MaintenanceTask>> GetTasksByPlanIdAsync(int planId);
        Task<IEnumerable<MaintenanceTask>> GetAllTasksAsync();
        Task<MaintenanceTask> AddTaskAsync(MaintenanceTask task);
        //Task<MaintenanceTask?> UpdateTaskAsync(int taskId, MaintenanceTask updatedTask);
        Task<bool> DeleteTaskAsync(int taskId);
    }
}