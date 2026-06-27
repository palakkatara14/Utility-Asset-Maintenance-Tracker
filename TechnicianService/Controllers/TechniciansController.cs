
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicianService.DTOs;
using TechnicianService.Services;

namespace TechnicianService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   // [Authorize]
    public class TechniciansController : ControllerBase
    {
        private readonly ITechnicianService _service;
        public TechniciansController(ITechnicianService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TechnicianDto>>> GetAll()
        {
            var technicians = await _service.GetAllAsync();
            return Ok(technicians);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TechnicianDto>> GetById(int id)
        {
            var technician = await _service.GetByIdAsync(id);
            if (technician == null) return NotFound();
            return Ok(technician);
        }

       //[Authorize(Roles = "Admin")]
        [HttpPost]
        //read data from request body
        public async Task<ActionResult<TechnicianDto>> Create([FromBody] TechnicianDto dto)
        {
            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.TechnicianID }, created);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<TechnicianDto>> Update(int id, [FromBody] TechnicianDto dto)
        {
            dto.TechnicianID = id;
            var updated = await _service.UpdateAsync(dto); //new assignment save
            if (updated == null) return NotFound();
            return Ok(updated);
        }

      //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
