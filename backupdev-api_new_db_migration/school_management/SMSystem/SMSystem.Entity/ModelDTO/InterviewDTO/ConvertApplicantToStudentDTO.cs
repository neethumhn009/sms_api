namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    public class ConvertApplicantToStudentDTO
    {
        public int ApplicantId { get; set; }
    }

    public class ConvertApplicantToStudentResponseDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public StudentDetailsDTO? Student { get; set; }
        public bool ParentAccountCreated { get; set; }
        public string? ParentEmail { get; set; }
        public ParentAccountDetailsDTO? ParentAccountDetails { get; set; }

    }
    public class ParentAccountDetailsDTO
    {
        public string ParentId { get; set; }
        public string ParentName { get; set; }
        public string ParentEmail { get; set; }
        public string? ParentMobile { get; set; }
        public bool IsNewAccount { get; set; }
        public bool RelationshipCreated { get; set; }
        public string AccountStatus { get; set; }
    }
    public class StudentDetailsDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string AdmissionNumber { get; set; }
        public string StudentCode { get; set; }
        public string? ClassName { get; set; }
        public string? AcademicYear { get; set; }
    }
}