namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class StudentListDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string AdmissionPrefix { get; set; } = string.Empty;
        public string AdmissionNumber { get; set; } = string.Empty;
    }
}
