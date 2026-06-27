namespace AssetService.Models
{
    public class Asset
    {
        public int AssetID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateTime InstallationDate { get; set; }
        public string Status { get; set; } = "Active";

        public ICollection<Location>? Locations { get; set; }
    }
}
