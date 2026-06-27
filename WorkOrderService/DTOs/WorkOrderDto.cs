namespace WorkOrderService.DTOs
{
    public class WorkOrderDto
    {
        public int WorkOrderID { get; set; }
        public int AssetID { get; set; }
        public int PlanID { get; set; }
        public int TaskID { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<AssignmentDto> Assignments { get; set; } = new();
    }
}
