namespace WorkOrderService.DTOs
{
    public class TaskDto
    {
        public int TaskID { get; set; }
        public string Description { get; set; } = string.Empty;
        public int EstimatedHours { get; set; }   
    }
}
