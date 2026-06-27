namespace TechnicianService.Models
{
    public class Technician
    {
        public int TechnicianID { get; set; }
        public string Name { get; set; }
        public string SkillSet { get; set; }

        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}
