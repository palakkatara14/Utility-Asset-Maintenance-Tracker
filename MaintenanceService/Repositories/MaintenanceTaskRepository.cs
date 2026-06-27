using MaintenanceService.Data;
using MaintenanceService.Models;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceService.Repositories
{
    public class MaintenanceTaskRepository : IMaintenanceTaskRepository
    {
        private readonly MaintenanceDbContext _context;

        public MaintenanceTaskRepository(MaintenanceDbContext context)
        {
            _context = context;
        }

       

        public async Task<IEnumerable<MaintenanceTask>> GetAllTasksAsync()
        {
            // Queries the MaintenanceTasks table directly to return all records
            return await _context.MaintenanceTasks.ToListAsync();
        }


        public async Task<MaintenanceTask> AddTaskAsync(MaintenanceTask task)
        {
            _context.MaintenanceTasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            var task = await _context.MaintenanceTasks.FindAsync(taskId);
            if (task == null) return false;

            _context.MaintenanceTasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}