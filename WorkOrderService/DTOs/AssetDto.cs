using System;

namespace WorkOrderService.DTOs
{
    public class AssetDto
    {
        public DateTime InstallationDate { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
    }
}
