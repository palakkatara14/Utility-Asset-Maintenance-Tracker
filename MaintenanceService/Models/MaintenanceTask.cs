using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MaintenanceService.Models
{
    public class MaintenanceTask
    {
        [Key]
        public int TaskID { get; set; }
        public int? PlanID { get; set; }
        public string Description { get; set; } = string.Empty;
        public int EstimatedHours { get; set; }

        [JsonIgnore]
        public MaintenancePlan? MaintenancePlan { get; set; }
    }
}


  