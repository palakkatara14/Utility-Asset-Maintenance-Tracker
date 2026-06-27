using System.ComponentModel.DataAnnotations;

namespace WorkOrderService.Models
{
    public class Assignment
    {
        [Key]
        public int AssignmentID { get; set; }
        public int WorkOrderID { get; set; }
        public int TechnicianID { get; set; }

        public WorkOrder? WorkOrder { get; set; }
        public Technician? Technician { get; set; }
    }
}
