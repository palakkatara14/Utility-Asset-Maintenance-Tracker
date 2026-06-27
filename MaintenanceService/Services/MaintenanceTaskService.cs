using MaintenanceService.DTOs;
using MaintenanceService.Models;
using MaintenanceService.Repositories;

namespace MaintenanceService.Services
{
    public class MaintenanceTaskService : IMaintenanceTaskService
    {
        private readonly IMaintenanceTaskRepository _taskRepository;

        public MaintenanceTaskService(IMaintenanceTaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

       

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _taskRepository.GetAllTasksAsync();
            return tasks.Select(MapToTaskDto);
        }

        public async Task<TaskDto> AddTaskAsync(MaintenanceTask task)
        {
            var created = await _taskRepository.AddTaskAsync(task);
            return MapToTaskDto(created);
        }

       

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            return await _taskRepository.DeleteTaskAsync(taskId);
        }

        private TaskDto MapToTaskDto(MaintenanceTask task)
        {
            return new TaskDto
            {
                TaskID = task.TaskID,
                Description = task.Description,
                EstimatedHours = task.EstimatedHours
            };
        }
    }
}