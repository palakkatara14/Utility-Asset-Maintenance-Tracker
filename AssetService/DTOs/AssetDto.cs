namespace AssetService.DTOs
{
    public class AssetDto
    {
        public int AssetID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateTime InstallationDate { get; set; }
        public string Status { get; set; } = "Active";
        public List<LocationDto>? Locations { get; set; }
    }
}
