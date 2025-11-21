using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelDTO.GradebookDTO
{
    public class StudentResultDto
    {
        public string? FirstName { get; set; }
        public string? MiddelName { get; set; }
        public int? RollNo { get; set; }
        public string? LastName { get; set; }
        public string? ClassName { get; set; }
        public string? DivisionName { get; set; }
        public string? ExamName { get; set; }

        public List<StudentMarkAndGradeDto>? Results { get; set; }
    }
}
