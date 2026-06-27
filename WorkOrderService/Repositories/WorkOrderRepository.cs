using Microsoft.EntityFrameworkCore;
using WorkOrderService.Data;
using WorkOrderService.Models;

namespace WorkOrderService.Repositories

{

    public class WorkOrderRepository : IWorkOrderRepository
    {

        private readonly WorkOrderDbContext _context;


        public WorkOrderRepository(WorkOrderDbContext context)

        {

            _context = context;

        }


        public async Task<IEnumerable<WorkOrder>> GetWorkOrdersAsync()

        {

            return await _context.WorkOrders

                .Include(w => w.Assignments)

                .ThenInclude(a => a.Technician)

                .ToListAsync();

        }


        public async Task<WorkOrder?> GetWorkOrderByIdAsync(int id)

        {

            return await _context.WorkOrders

                .Include(w => w.Assignments)

                .ThenInclude(a => a.Technician)

                .FirstOrDefaultAsync(w => w.WorkOrderID == id);

        }


        public async Task<WorkOrder> AddWorkOrderAsync(WorkOrder workOrder)

        {

            _context.WorkOrders.Add(workOrder);

            await _context.SaveChangesAsync();

            return workOrder;

        }

    }

}