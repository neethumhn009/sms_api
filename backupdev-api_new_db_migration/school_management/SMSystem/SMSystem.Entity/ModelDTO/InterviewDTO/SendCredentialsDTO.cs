namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    public class SendCredentialsDTO
    {
        public int StudentId { get; set; }
        public string? ParentEmail { get; set; } // Optional - if not provided, will use from applicant data
    }

    public class SendCredentialsResponseDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string? EmailSentTo { get; set; }
        public bool IsNewPassword { get; set; }
    }
}