namespace TechnicianService.DTOs
{
    public class AssignmentDto
    {
        public int AssignmentID { get; set; }
        public int WorkOrderID { get; set; }
        public int TechnicianID { get; set; }
        public TechnicianDto? Technician { get; set; }
    }
}
