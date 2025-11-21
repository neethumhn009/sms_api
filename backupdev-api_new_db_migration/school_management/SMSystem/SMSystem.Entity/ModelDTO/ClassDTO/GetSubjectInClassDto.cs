using SMSystem.Entity.ModelDTO.SubjectDTO;

namespace SMSystem.Entity.ModelDTO.ClassDTO
{
    public class GetSubjectInClassDto
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; } = " ";

        public List<ClassSubjectDto> Subjects { get; set; }

    }

    public class ClassSubjectDto {
        public int SubjectId { get; set; }
        public string? Name { get; set; }
        public string? SubjectTypeName { get; set; } = string.Empty;

    }
}
