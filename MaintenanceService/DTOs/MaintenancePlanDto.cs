using System.Text.Json.Serialization;

namespace MaintenanceService.DTOs
{
    public class MaintenancePlanDto
    {

        public int PlanID { get; set; }
        public int AssetID { get; set; }

        public string Frequency { get; set; } = string.Empty;
        // Added Asset Type property for API output
        public string Type { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public List<TaskDto>? Tasks { get; set; }
    }
}
