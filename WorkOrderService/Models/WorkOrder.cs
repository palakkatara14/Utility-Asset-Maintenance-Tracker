using WorkOrderService.Models;

public class WorkOrder
{
    public int WorkOrderID { get; set; }
    public int AssetID { get; set; }
    public int PlanID { get; set; }
    public int TaskID { get; set; }
    public DateTime ScheduledDate { get; set; }
    public string Status { get; set; } = "Pending";

    public ICollection<Assignment> Assignments { get; set; }
}
