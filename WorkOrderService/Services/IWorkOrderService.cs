//using WorkOrderService.Models;

//namespace WorkOrderService.Services
//{
//    public interface IWorkOrderService
//    {
//        Task<IEnumerable<WorkOrder>> GetWorkOrdersAsync();
//        Task<WorkOrder?> GetWorkOrderByIdAsync(int id);
//        Task<WorkOrder> AddWorkOrderAsync(WorkOrder workOrder);

//        // Auto-generate work orders from MaintenanceService tasks
//        Task GenerateWorkOrdersForAssetAsync(int assetId);
//    }
//}


using WorkOrderService.DTOs;
using WorkOrderService.Models;

namespace WorkOrderService.Services
{
    public interface IWorkOrderService
    {

        Task<IEnumerable<WorkOrder>> GetWorkOrdersAsync();
        Task<WorkOrder?> GetWorkOrderByIdAsync(int id);
        Task<WorkOrder> AddWorkOrderAsync(WorkOrder workOrder);
        Task GenerateWorkOrdersForAssetAsync(int assetId, string token);


        Task<AssignmentDto?> AssignTechnicianAsync(int workOrderId, int technicianId, string token);
        Task<WorkLogDto?> LogWorkAsync(WorkLogDto dto, string token);
        Task UpdateWorkOrderStatusAsync(int workOrderId, string status);
    }
}
