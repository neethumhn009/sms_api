using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class WeeklyTeacherUsage
    {
        public int Id { get; set; }
        public string? Day { get; set; }
        public string? Teacher { get; set; }
        public int? LecturesTaken { get; set; }
        public string? SchoolSection { get; set; }

        [ForeignKey("School")]
        public int? SchoolId { get; set; }
        public School? School { get; set; }
    }
}
