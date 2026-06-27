//using Microsoft.EntityFrameworkCore;
//using System.Text.Json;
//using WorkOrderService.Models;
//using WorkOrderService.Repositories;
//using WorkOrderService.Data;
//using WorkOrderService.DTOs;

//namespace WorkOrderService.Services
//{
//    public class WorkOrderService : IWorkOrderService
//    {
//        private readonly IWorkOrderRepository _repository;
//        private readonly WorkOrderDbContext _context;
//        private readonly HttpClient _httpClient;

//        // Runtime constructor
//        public WorkOrderService(IWorkOrderRepository repository, WorkOrderDbContext context, IHttpClientFactory httpClientFactory)
//        {
//            _repository = repository;
//            _context = context;
//            _httpClient = httpClientFactory.CreateClient();
//        }

//        // Design-time constructor
//        public WorkOrderService(IWorkOrderRepository repository, WorkOrderDbContext context)
//        {
//            _repository = repository;
//            _context = context;
//            _httpClient = new HttpClient();
//        }

//        public async Task<IEnumerable<WorkOrder>> GetWorkOrdersAsync()
//        {
//            return await _repository.GetWorkOrdersAsync();
//        }

//        public async Task<WorkOrder?> GetWorkOrderByIdAsync(int id)
//        {
//            return await _repository.GetWorkOrderByIdAsync(id);
//        }

//        public async Task<WorkOrder> AddWorkOrderAsync(WorkOrder workOrder)
//        {
//            return await _repository.AddWorkOrderAsync(workOrder);
//        }

//        public async Task GenerateWorkOrdersForAssetAsync(int assetId)
//        {

//            var response = await _httpClient.GetAsync($"http://localhost:5110/api/maintenanceplans?assetID={assetId}");
//            response.EnsureSuccessStatusCode();

//            var json = await response.Content.ReadAsStringAsync();
//            var plans = JsonSerializer.Deserialize<List<MaintenancePlanDto>>(json,
//                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

//            if (plans == null) return;


//            var assetResponse = await _httpClient.GetAsync($"http://localhost:5084/api/assets/{assetId}");
//            if (!assetResponse.IsSuccessStatusCode)
//            {
//                Console.WriteLine($"❌ Asset {assetId} not found in AssetService. Cannot generate work orders.");
//                return;
//            }

//            var assetJson = await assetResponse.Content.ReadAsStringAsync();
//            var asset = JsonSerializer.Deserialize<AssetDto>(assetJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

//            foreach (var plan in plans)
//            {
//                if (plan.Tasks == null || !plan.Tasks.Any())
//                    continue;

//                foreach (var task in plan.Tasks)
//                {

//                    DateTime scheduledDate = DateTime.Now;
//                    if (asset != null && asset.InstallationDate != default)
//                    {
//                        switch (plan.Frequency.ToLower())
//                        {
//                            case "quarterly":
//                                scheduledDate = asset.InstallationDate.AddMonths(3);
//                                break;
//                            case "yearly":
//                                scheduledDate = asset.InstallationDate.AddYears(1);
//                                break;
//                            case "monthly":
//                                scheduledDate = asset.InstallationDate.AddMonths(1);
//                                break;
//                            default:
//                                scheduledDate = DateTime.Now;
//                                break;
//                        }
//                    }

//                    Console.WriteLine($"➡️ Adding WorkOrder for Asset {assetId}, Task {task.TaskID} - {task.Description}, Scheduled: {scheduledDate}");

//                    var workOrder = new WorkOrder
//                    {
//                        AssetID = assetId, 
//                        TaskID = task.TaskID,
//                        ScheduledDate = scheduledDate,
//                        Status = "Pending"
//                    };

//                    await _repository.AddWorkOrderAsync(workOrder);
//                }
//            }

//            Console.WriteLine($"Total WorkOrders in DB after save: {_context.WorkOrders.Count()}");
//        }
//    }
//}






//using Microsoft.EntityFrameworkCore;
//using WorkOrderService.Models;
//using WorkOrderService.Repositories;
//using WorkOrderService.Data;
//using WorkOrderService.DTOs;

//namespace WorkOrderService.Services
//{
//    public class WorkOrderService : IWorkOrderService
//    {
//        private readonly IWorkOrderRepository _repository;
//        private readonly WorkOrderDbContext _context;
//        private readonly HttpClient _httpClient;

//        public WorkOrderService(IWorkOrderRepository repository, WorkOrderDbContext context, IHttpClientFactory httpClientFactory)
//        {
//            _repository = repository;
//            _context = context;
//            _httpClient = httpClientFactory.CreateClient();
//        }

//        public WorkOrderService(IWorkOrderRepository repository, WorkOrderDbContext context)
//        {
//            _repository = repository;
//            _context = context;
//            _httpClient = new HttpClient();
//        }

//        public async Task<IEnumerable<WorkOrder>> GetWorkOrdersAsync()
//        {
//            return await _repository.GetWorkOrdersAsync();
//        }

//        public async Task<WorkOrder?> GetWorkOrderByIdAsync(int id)
//        {
//            return await _repository.GetWorkOrderByIdAsync(id);
//        }

//        public async Task<WorkOrder> AddWorkOrderAsync(WorkOrder workOrder)
//        {
//            workOrder.Status = "Pending";
//            return await _repository.AddWorkOrderAsync(workOrder);
//        }

//        public async Task GenerateWorkOrdersForAssetAsync(int assetId)
//        {
//            var response = await _httpClient.GetAsync($"http://localhost:5110/api/maintenanceplans?assetID={assetId}");
//            response.EnsureSuccessStatusCode();

//            var plans = await response.Content.ReadFromJsonAsync<List<MaintenancePlanDto>>();
//            if (plans == null) return;

//            var assetResponse = await _httpClient.GetAsync($"http://localhost:5084/api/assets/{assetId}");
//            if (!assetResponse.IsSuccessStatusCode) return;

//            var asset = await assetResponse.Content.ReadFromJsonAsync<AssetDto>();

//            foreach (var plan in plans)
//            {
//                if (plan.Tasks == null || !plan.Tasks.Any()) continue;

//                foreach (var task in plan.Tasks)
//                {
//                    DateTime scheduledDate = DateTime.Now;
//                    if (asset != null && asset.InstallationDate != default)
//                    {
//                        switch (plan.Frequency.ToLower())
//                        {
//                            case "quarterly": scheduledDate = asset.InstallationDate.AddMonths(3); break;
//                            case "yearly": scheduledDate = asset.InstallationDate.AddYears(1); break;
//                            case "monthly": scheduledDate = asset.InstallationDate.AddMonths(1); break;
//                            default: scheduledDate = DateTime.Now; break;
//                        }
//                    }

//                    var workOrder = new WorkOrder
//                    {
//                        AssetID = assetId,
//                        TaskID = task.TaskID,
//                        ScheduledDate = scheduledDate,
//                        Status = "Pending"
//                    };

//                    await _repository.AddWorkOrderAsync(workOrder);
//                }
//            }
//        }

//        public async Task<AssignmentDto?> AssignTechnicianAsync(int workOrderId, int technicianId)
//        {
//            var dto = new AssignmentDto { WorkOrderID = workOrderId, TechnicianID = technicianId };
//            var response = await _httpClient.PostAsJsonAsync("http://localhost:5241/api/assignments", dto);
//            response.EnsureSuccessStatusCode();
//            var assignment = await response.Content.ReadFromJsonAsync<AssignmentDto>();

//            await UpdateWorkOrderStatusAsync(workOrderId, "In Progress");
//            return assignment;
//        }

//        public async Task<WorkLogDto?> LogWorkAsync(WorkLogDto dto)
//        {
//            var response = await _httpClient.PostAsJsonAsync("http://localhost:5241/api/worklogs", dto);
//            response.EnsureSuccessStatusCode();
//            var workLog = await response.Content.ReadFromJsonAsync<WorkLogDto>();

//            // Resolve WorkOrderID from Assignment
//            var assignment = await _context.Assignments.FindAsync(dto.AssignmentID);
//            if (assignment != null)
//            {
//                await UpdateWorkOrderStatusAsync(assignment.WorkOrderID, "Completed");
//            }

//            return workLog;
//        }

//        public async Task UpdateWorkOrderStatusAsync(int workOrderId, string status)
//        {
//            var workOrder = await _context.WorkOrders.FindAsync(workOrderId);
//            if (workOrder == null) return;
//            workOrder.Status = status;
//            await _context.SaveChangesAsync();
//        }
//    }
//}




using Microsoft.EntityFrameworkCore;
using WorkOrderService.Models;
using WorkOrderService.Repositories;
using WorkOrderService.Data;
using WorkOrderService.DTOs;

namespace WorkOrderService.Services
{
    public class WorkOrderService : IWorkOrderService
    {
        private readonly IWorkOrderRepository _repository;
        private readonly WorkOrderDbContext _context;
        private readonly HttpClient _httpClient;

        // Runtime constructor
        public WorkOrderService(IWorkOrderRepository repository, WorkOrderDbContext context, IHttpClientFactory httpClientFactory)
        {
            _repository = repository;
            _context = context;
            _httpClient = httpClientFactory.CreateClient();
        }

        // Design-time constructor
        public WorkOrderService(IWorkOrderRepository repository, WorkOrderDbContext context)
        {
            _repository = repository;
            _context = context;
            _httpClient = new HttpClient();
        }

        // Get all work orders
        public async Task<IEnumerable<WorkOrder>> GetWorkOrdersAsync()
        {
            return await _repository.GetWorkOrdersAsync();
        }

        // Get work order by ID
        public async Task<WorkOrder?> GetWorkOrderByIdAsync(int id)
        {
            return await _repository.GetWorkOrderByIdAsync(id);
        }

        // Add new work order
        public async Task<WorkOrder> AddWorkOrderAsync(WorkOrder workOrder)
        {
            workOrder.Status = "Pending";
            return await _repository.AddWorkOrderAsync(workOrder);
        }

        // Generate work orders for an asset
        public async Task GenerateWorkOrdersForAssetAsync(int assetId, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"http://localhost:5110/api/maintenanceplans?assetID={assetId}");
            response.EnsureSuccessStatusCode();

            var plans = await response.Content.ReadFromJsonAsync<List<MaintenancePlanDto>>();
            if (plans == null) return;

            var assetResponse = await _httpClient.GetAsync($"http://localhost:5084/api/assets/{assetId}");
            if (!assetResponse.IsSuccessStatusCode) return;

            var asset = await assetResponse.Content.ReadFromJsonAsync<AssetDto>();

            foreach (var plan in plans)
            {
                if (plan.Tasks == null || !plan.Tasks.Any()) continue;

                foreach (var task in plan.Tasks)
                {
                    DateTime scheduledDate = DateTime.Now;
                    if (asset != null && asset.InstallationDate != default)
                    {
                        switch (plan.Frequency.ToLower())
                        {
                            case "quarterly": scheduledDate = asset.InstallationDate.AddMonths(3); break;
                            case "yearly": scheduledDate = asset.InstallationDate.AddYears(1); break;
                            case "monthly": scheduledDate = asset.InstallationDate.AddMonths(1); break;
                            default: scheduledDate = DateTime.Now; break;
                        }
                    }

                    var workOrder = new WorkOrder
                    {
                        AssetID = assetId,
                      //  PlanID = plan.PlanID,
                        TaskID = task.TaskID,
                        ScheduledDate = scheduledDate,
                        Status = "Pending"
                    };

                    await _repository.AddWorkOrderAsync(workOrder);
                }
            }
        }

        public async Task<AssignmentDto?> AssignTechnicianAsync(int workOrderId, int technicianId, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Sync technician from TechnicianService into WorkOrderDB if not exists
            var existing = await _context.Technicians.FindAsync(technicianId);
            if (existing == null)
            {
                var techResponse = await _httpClient.GetAsync($"http://localhost:5241/api/technicians/{technicianId}");
                if (techResponse.IsSuccessStatusCode)
                {
                    var techDto = await techResponse.Content.ReadFromJsonAsync<TechnicianDto>();
                    if (techDto != null)
                    {
                        await _context.Database.ExecuteSqlRawAsync(@"
                            SET IDENTITY_INSERT Technicians ON;
                            INSERT INTO Technicians (TechnicianID, Name, SkillSet) VALUES ({0}, {1}, {2});
                            SET IDENTITY_INSERT Technicians OFF;",
                            techDto.TechnicianID, techDto.Name, techDto.SkillSet);
                    }
                }
            }

            var dto = new AssignmentDto { WorkOrderID = workOrderId, TechnicianID = technicianId };
            var response = await _httpClient.PostAsJsonAsync("http://localhost:5241/api/assignments", dto);
            response.EnsureSuccessStatusCode();
            var assignment = await response.Content.ReadFromJsonAsync<AssignmentDto>();

            var localAssignment = new Assignment
            {
                WorkOrderID = assignment.WorkOrderID,
                TechnicianID = assignment.TechnicianID
            };
            _context.Assignments.Add(localAssignment);
            await _context.SaveChangesAsync();

            await UpdateWorkOrderStatusAsync(workOrderId, "In Progress");
            return assignment;
        }

        
        public async Task<WorkLogDto?> LogWorkAsync(WorkLogDto dto, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PostAsJsonAsync("http://localhost:5241/api/worklogs", dto);
            response.EnsureSuccessStatusCode();
            var workLog = await response.Content.ReadFromJsonAsync<WorkLogDto>();

            var assignment = await _context.Assignments.FindAsync(dto.AssignmentID);
            if (assignment != null)
            {
                await UpdateWorkOrderStatusAsync(assignment.WorkOrderID, "Completed");
            }

            return workLog;
        }

        // Update WorkOrder status
        public async Task UpdateWorkOrderStatusAsync(int workOrderId, string status)
        {
            var workOrder = await _context.WorkOrders.FindAsync(workOrderId);
            if (workOrder == null) return;
            workOrder.Status = status;
            await _context.SaveChangesAsync();
        }
    }
}
