namespace TechnicianService.Models
{
    public class Assignment
    {
        public int AssignmentID { get; set; }
        public int WorkOrderID { get; set; }   
        public int TechnicianID { get; set; }

        public Technician Technician { get; set; }
    }
}
