using WorkOrderService.Models;

namespace WorkOrderService.Repositories
{
    public interface IWorkOrderRepository
    {
        Task<IEnumerable<WorkOrder>> GetWorkOrdersAsync();
        Task<WorkOrder?> GetWorkOrderByIdAsync(int id);
        Task<WorkOrder> AddWorkOrderAsync(WorkOrder workOrder);
    }
}
