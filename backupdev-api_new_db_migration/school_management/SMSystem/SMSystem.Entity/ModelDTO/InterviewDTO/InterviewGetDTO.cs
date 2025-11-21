using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    public class InterviewGetDTO
    {
        public int InterviewId { get; set; }
        public int ApplicantId { get; set; }
        public DateTime InterviewDateTime { get; set; }
        public string Panel { get; set; }
        public int? Score { get; set; }
        //public InterviewStatus InterviewStatus { get; set; }
        //public string InterviewStatusName { get; set; } // ? Status as string
        //  Use ApplicationStatus
        public bool IsPresent { get; set; }
        public ApplicationStatus ApplicationStatus { get; set; }
        public string ApplicationStatusName { get; set; }

        // ? Applicant details
        public ApplicantDetailsDTO? Applicant { get; set; }
    }

    public class ApplicantDetailsDTO
    {
        public int ApplicantId { get; set; }
        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public DateOnly DOB { get; set; }
        public string Gender { get; set; }
        public string? ClassName { get; set; }
        public string? SchoolName { get; set; }
        public string? AcademicYear { get; set; }
        public string ApplicationStatus { get; set; }
        public string? ApplicationFeePaymentStatus { get; set; }
        public string? AdmissionFeePaymentStatus { get; set; }
        public string? RejectionReason { get; set; }

    }
}