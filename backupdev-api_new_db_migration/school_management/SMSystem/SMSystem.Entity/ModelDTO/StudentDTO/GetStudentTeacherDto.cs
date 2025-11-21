namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class GetStudentTeacherDto
    {
        public string TeacherId { get; set; }
        public string Name { get; set; }
        public string? TeacherCodePrefix { get; set; }
        public string? TeacherCodeNumber { get; set; }
        public string Designation { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public  List<string> Subjects { get; set; }
        
    }
}
