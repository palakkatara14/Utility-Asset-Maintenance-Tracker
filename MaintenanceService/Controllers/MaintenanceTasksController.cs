

using Microsoft.AspNetCore.Mvc;
using MaintenanceService.Models;
using MaintenanceService.Services;
using MaintenanceService.DTOs;

namespace MaintenanceService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenanceTasksController : ControllerBase
    {
        private readonly IMaintenanceTaskService _taskService;

        public MaintenanceTasksController(IMaintenanceTaskService taskService)
        {
            _taskService = taskService;
        }



        // GET: api/MaintenanceTasks/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetAllTasks()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return Ok(tasks);
        }

        // POST: api/MaintenanceTasks
        [HttpPost]
        public async Task<ActionResult<TaskDto>> AddTask([FromBody] MaintenanceTask task)
        {
            var taskDto = await _taskService.AddTaskAsync(task);
            return CreatedAtAction(nameof(GetAllTasks), null, taskDto);
        }

   

        // DELETE: api/MaintenanceTasks/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var success = await _taskService.DeleteTaskAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}