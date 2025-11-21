namespace SMSystem.Entity.ModelDTO.TeacherDTO
{
    public class GetAllTeacherDto
    {
        public string Id { get; set; }
        public string TeacherCode { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? DateOfJoin { get; set; }
        public List<ClassTeacherDTO>? ClassteacherOf { get; set; }
        public List<ClassTeacherDTO>? ClassesTaking { get; set; }
        public List<string>? SubjectsHandling { get; set; }
        public int department { get; set; }
        public string departmentname { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public string? ProfileImage { get; set; }


    }
    public class ClassTeacherDTO
    {
        public string? ClassName { get; set; }
        public List<string>? Divisions { get; set; }
    }
}
