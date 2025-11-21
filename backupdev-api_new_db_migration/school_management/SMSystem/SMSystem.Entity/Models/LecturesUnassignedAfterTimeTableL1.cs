using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class LecturesUnassignedAfterTimeTableL1
    {
        public int Id { get; set; }
        public string? Day { get; set; }
        public string? Period { get; set; }
        public string? Class { get; set; }
        public string? SchoolSection { get; set; }

        [ForeignKey("School")]
        public int? SchoolId { get; set; }
        public School? School { get; set; }
    }
}