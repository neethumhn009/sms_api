namespace SMSystem.Entity.ModelDTO.TeacherDTO
{
    public class AssignTeacherSubjectsDto
    {
        public required string UserId { get; set; }
        public required List<int> SubjectIds { get; set; }
    }
}