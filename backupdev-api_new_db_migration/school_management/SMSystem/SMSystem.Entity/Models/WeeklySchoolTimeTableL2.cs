using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class WeeklySchoolTimeTableL2
    {
        public int Id { get; set; }
        public int? WeekNumber { get; set; }
        public string? SchoolSection { get; set; }
        public string? SchoolClass { get; set; }
        public string? SchoolDivision { get; set; }
        public string? Subject { get; set; }
        public string? SchoolPeriod { get; set; }
        public string? WeekDay { get; set; }
        public string? Teacher { get; set; }
        
        [ForeignKey("School")]
        public int? SchoolId { get; set; }
        public School? School { get; set; }
    }
}