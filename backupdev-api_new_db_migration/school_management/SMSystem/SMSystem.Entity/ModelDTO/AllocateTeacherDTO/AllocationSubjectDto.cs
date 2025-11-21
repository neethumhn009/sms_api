using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.AllocateTeacherDTO
{
    public class AllocationSubjectDto
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public SubjectTypeEnum subjectTypeEnum { get; set; }
        public string? subjecttype { get; set; }
    }
}
