using System.ComponentModel.DataAnnotations;

namespace WorkOrderService.Models
{
    public class Technician
    {
        [Key]
        public int TechnicianID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SkillSet { get; set; } = string.Empty;
    }
}
