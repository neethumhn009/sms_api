using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelDTO.GradebookDTO
{
    public class StudentResultGradeBook
    {
        public GetGradebookDTO Gradebook { get; set; }
        public List<StudentResultDto> StudentResults { get; set; }
    }
}
