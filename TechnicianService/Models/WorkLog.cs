namespace TechnicianService.Models
{
    public class WorkLog
    {
        public int WorkLogID { get; set; }
        public int AssignmentID { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Notes { get; set; } = string.Empty;

        public Assignment ?Assignment { get; set; }
    }
}
