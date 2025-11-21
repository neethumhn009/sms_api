using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class SchoolMasterDataLecturesRemaining
    {
        public int Id { get; set; }
        public string? SchoolSection { get; set; }
        public string? Class { get; set; }
        public string? Subject { get; set; }
        public string? Teacher { get; set; }
        public int? LecturesAssigned { get; set; }
        public int? LecturesPerWeek { get; set; }
        public int? LectureRemaining { get; set; }
        [ForeignKey("School")]
        public int? SchoolId { get; set; }
        public School? School { get; set; }
    }
}