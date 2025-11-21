namespace SMSystem.Entity.ModelDTO.AllocateTeacherDTO
{
    public class AllocateTeacherGETDto
    {
        public int AllocationId { get; set; }

        public string TeacherId { get; set; }
        public string TeacherFirstName { get; set; }
        public string TeacherMiddleName { get; set; }
        public string TeacherLastName { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public List<AllocationClassDto> Allocations { get; set; }

    }
    public class HomeworkCountDTO
    {
        public int ActiveHomeworkCount { get; set; }
    }
    public class TeacherClassSubjectStudentCountDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string SubjectTypeName { get; set; }
        public int StudentCount { get; set; }
        public bool IsClassTeacher { get; set; }
    }


}
