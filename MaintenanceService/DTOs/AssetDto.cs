//namespace MaintenanceService.DTOs
//{
//    public class AssetDto
//    {
//        public int AssetID { get; set; }
//        public string Type { get; set; } = string.Empty;
//    }
//}





namespace MaintenanceService.DTOs
{
    public class AssetDto
    {
        public int AssetID { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty; // FIXED: Name process handle karne ke liye property added
    }
}