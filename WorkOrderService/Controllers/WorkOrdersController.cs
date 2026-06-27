
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkOrderService.DTOs;
using WorkOrderService.Models;
using WorkOrderService.Services;

namespace WorkOrderService.Controllers
{
    public class AssignTechnicianRequest
    {
        public int TechnicianId { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WorkOrdersController : ControllerBase
    {
        private readonly IWorkOrderService _workOrderService;

        public WorkOrdersController(IWorkOrderService workOrderService)
        {
            _workOrderService = workOrderService;
        }

        private string GetToken()
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            return authHeader.StartsWith("Bearer ") ? authHeader.Substring(7) : string.Empty;
        }

        // Get all work orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkOrderDto>>> GetWorkOrders()
        {
            var workOrders = await _workOrderService.GetWorkOrdersAsync();

            var dtos = workOrders.Select(w => new WorkOrderDto
            {
                WorkOrderID = w.WorkOrderID,
                AssetID = w.AssetID,
                PlanID = w.PlanID,
                TaskID = w.TaskID,
                ScheduledDate = w.ScheduledDate,
                Status = w.Status,
                Assignments = w.Assignments.Select(a => new AssignmentDto
                {
                    AssignmentID = a.AssignmentID,
                    TechnicianID = a.TechnicianID,
                    Technician = a.Technician == null ? null : new TechnicianDto
                    {
                        TechnicianID = a.Technician.TechnicianID,
                        Name = a.Technician.Name,
                        SkillSet = a.Technician.SkillSet
                    }
                }).ToList()
            }).ToList();

            return Ok(dtos);
        }

        // Generate work orders for an asset
        [HttpPost("generate/{assetId}")]
        public async Task<IActionResult> GenerateWorkOrders(int assetId)
        {
            await _workOrderService.GenerateWorkOrdersForAssetAsync(assetId, GetToken());
            return Ok($"Work orders generated for Asset {assetId}");
        }

        // Assign Technician -> Status = In Progress
        [HttpPost("{id}/assign")]
        public async Task<IActionResult> AssignTechnician(int id, [FromBody] AssignTechnicianRequest request)
        {
            var assignment = await _workOrderService.AssignTechnicianAsync(id, request.TechnicianId, GetToken());
            var updatedWorkOrder = await _workOrderService.GetWorkOrderByIdAsync(id);

            return Ok(new
            {
                Message = "Technician assigned.",
                TechnicianServiceAssignmentID = assignment!.AssignmentID,
                WorkOrder = updatedWorkOrder,
                Assignment = assignment
            });
        }

        // Log Work -> Status = Completed
        [HttpPost("{id}/log")]
        public async Task<IActionResult> LogWork(int id, [FromBody] WorkLogDto dto)
        {
            var log = await _workOrderService.LogWorkAsync(dto, GetToken());
            var updatedWorkOrder = await _workOrderService.GetWorkOrderByIdAsync(id);

            return Ok(new
            {
                WorkLog = log
            });
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            await _workOrderService.UpdateWorkOrderStatusAsync(id, request.Status);
            var updatedWorkOrder = await _workOrderService.GetWorkOrderByIdAsync(id);
            return Ok(updatedWorkOrder);
        }
    }

    public class UpdateStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }
}