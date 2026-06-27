using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicianService.DTOs;
using TechnicianService.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechnicianService.Controllers

{

    [ApiController]

    [Route("api/[controller]")]

    //[Authorize]
    public class AssignmentsController : ControllerBase    {

    private readonly IAssignmentService _service;


    public AssignmentsController(IAssignmentService service) => _service = service;


    [HttpGet]

    public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetAll()

    {

        var assignments = await _service.GetAllAsync();

        return Ok(assignments);

    }


    [HttpGet("{id}")]

    public async Task<ActionResult<AssignmentDto>> GetById(int id)

    {

        var assignment = await _service.GetByIdAsync(id);

        if (assignment == null) return NotFound();

        return Ok(assignment);

    }


    [HttpGet("bytechnician/{technicianId}")]

    public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetByTechnician(int technicianId)

    {

        var assignments = await _service.GetByTechnicianAsync(technicianId);

        if (assignments == null || !assignments.Any()) return NotFound();

        return Ok(assignments);

    }


    [HttpPost]

    public async Task<ActionResult<AssignmentDto>> Create([FromBody] AssignmentDto dto)

    {

        var created = await _service.AddAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = created.AssignmentID }, created);

    }


    [HttpDelete("{id}")]

    public async Task<IActionResult> Delete(int id)

    {

        var existing = await _service.GetByIdAsync(id);

        if (existing == null) return NotFound();


        await _service.DeleteAsync(id);

        return NoContent();

    }

}

}