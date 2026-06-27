
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MaintenanceService.Models
{
    public class MaintenancePlan
    {
        [Key]
        public int PlanID { get; set; }

        public int AssetID { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Frequency { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ICollection<MaintenanceTask> Tasks { get; set; } = new List<MaintenanceTask>();
    }
}


