namespace SMSystem.Entity.Models
{
    public class SchoolMasterDataLecturesAssigned
    {
        public int Id { get; set; }
        public int? ClassId { get; set; }
        public string? Class { get; set; }
        public int? DivisionId { get; set; }
        public string? Division { get; set; }
        public int? SubjectId { get; set; }
        public string? Subject { get; set; }
        public string? TeacherId { get; set; }
        public string? Teacher { get; set; }
        public int? LecturesAssigned { get; set; }
        public int? LecturesPerWeek { get; set; }
        public int? SchoolId { get; set; }
        public School? School { get; set; }
    }
}