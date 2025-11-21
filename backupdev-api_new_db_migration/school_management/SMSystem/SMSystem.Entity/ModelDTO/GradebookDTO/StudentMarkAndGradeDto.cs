using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.GradebookDTO
{
    public class StudentMarkAndGradeDto
    {
        public string? Mark { get; set; }
        public int SubjectId { get; set; }
        public string? Subject { get; set; }
        public string? Grade { get; set; }
        public int? ExamMinimumMark { get; set; }
        public int? ExamTotalMark { get; set; }
        public Teachercomment? Remarks { get; set; }
    }
}
