
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MaintenanceService.Models;
using MaintenanceService.Services;
using MaintenanceService.DTOs;

namespace MaintenanceService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenancePlansController : ControllerBase
    {
        private readonly IMaintenanceService _maintenanceService;

        public MaintenancePlansController(IMaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MaintenancePlanDto>>> GetPlans([FromQuery] int? assetId)
        {
            var plans = await _maintenanceService.GetPlansAsync(assetId);
            return Ok(plans);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<MaintenancePlanDto>> GetPlan(int id)
        {
            var plan = await _maintenanceService.GetPlanByIdAsync(id);
            if (plan == null) return NotFound();
            return Ok(plan);
        }

        [HttpPost]
        public async Task<ActionResult<MaintenancePlanDto>> AddPlan([FromBody] MaintenancePlan plan)
        {
            var planDto = await _maintenanceService.AddPlanAsync(plan);
            return CreatedAtAction(nameof(GetPlan), new { id = planDto.PlanID }, planDto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<MaintenancePlanDto>> UpdatePlan(int id, [FromBody] MaintenancePlan plan)
        {
            var updatedPlanDto = await _maintenanceService.UpdatePlanAsync(id, plan);
            if (updatedPlanDto == null) return NotFound();
            return Ok(updatedPlanDto);
        }

        [HttpPost("generate-plans")]
        [AllowAnonymous]
        public async Task<IActionResult> GeneratePlans([FromBody] AssetDto asset)
        {
            // FIXED: asset.Name ko yahan pass kiya taaki pipeline breakdown khatam ho sake
            await _maintenanceService.ExecuteGeneratePlansStoredProcedureAsync(asset.AssetID, asset.Type, asset.Name);

            return Ok($"Plans created successfully for Asset {asset.Name}");
        }
    }
}