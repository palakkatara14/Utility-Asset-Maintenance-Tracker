using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicianService.DTOs;
using TechnicianService.Services;

namespace TechnicianService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class WorkLogsController : ControllerBase
    {
        private readonly IWorkLogService _service;
        public WorkLogsController(IWorkLogService service) => _service = service;

       
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkLogDto>>> GetAll()
        {
            var logs = await _service.GetAllAsync();
            return Ok(logs);
        }

    
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkLogDto>> GetById(int id)
        {
            var log = await _service.GetByIdAsync(id);
            if (log == null) return NotFound();
            return Ok(log);
        }



        [HttpGet("byassignment/{assignmentId}")]
        public async Task<ActionResult<IEnumerable<WorkLogDto>>> GetByAssignment(int assignmentId)

        {

            var logs = await _service.GetByAssignmentAsync(assignmentId);

            if (logs == null || !logs.Any()) return NotFound();

            return Ok(logs);

        }

        [HttpPost]
        public async Task<ActionResult<WorkLogDto>> Create([FromBody] WorkLogDto dto)
        {
            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.WorkLogID }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<WorkLogDto>> Update(int id, [FromBody] WorkLogDto dto)
        {
            dto.WorkLogID = id;
            var updated = await _service.UpdateAsync(dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
