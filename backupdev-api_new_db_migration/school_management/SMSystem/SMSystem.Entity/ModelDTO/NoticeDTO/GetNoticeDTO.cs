namespace SMSystem.Entity.ModelDTO.NoticeDTO
{
    public class GetNoticeDTO
    {
        public int NoticeId { get; set; }
        public string Title { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public string Message { get; set; }
        public List<RecipientDTO> Recipients { get; set; }
        public List<ClassDTO> Classes { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
    }

    public class RecipientDTO
    {
        public string RecipientTypeId { get; set; } 
        public string? RecipientTypeName { get; set; }
    }

    public class ClassDTO
    {
        public int ClassId { get; set; }
        public string? ClassName { get; set; }
    }
}
