namespace WorkOrderService.DTOs
{
    public class MaintenancePlanDto
    {
        public int PlanID { get; set; }
        public int AssetID { get; set; }
        public string Frequency { get; set; } = string.Empty;

        public List<TaskDto> Tasks { get; set; } = new();

    }
}
