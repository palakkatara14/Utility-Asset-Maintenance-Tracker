namespace AssetService.Models
{
    public class Location
    {
        public int LocationID { get; set; }
        public int AssetID { get; set; }
        public string Region { get; set; } = string.Empty;
        public string SiteCode { get; set; } = string.Empty;

        //public Asset? Asset { get; set; }
    }
}
