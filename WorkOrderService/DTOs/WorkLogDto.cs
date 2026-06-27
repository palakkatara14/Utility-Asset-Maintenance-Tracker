namespace WorkOrderService.DTOs
{
    public class WorkLogDto
    {
        public int WorkLogID { get; set; }
        public int AssignmentID { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
