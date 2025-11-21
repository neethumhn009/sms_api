using SMSystem.Entity.Models;
using SMSystem.Entity.ModelDTO.InterviewDTO;
using SMSystem.Entity.Models.Shared;

public interface IInterviewRepository
{
    Task<Interview> AddInterviewAsync(CreateInterviewDTO dto);
    Task<bool> UpdateInterviewAsync(UpdateInterviewDTO dto);
    Task<Interview?> RescheduleInterviewAsync(int interviewId, DateTime newDateTime, string? newPanel = null);
    
    Task<bool> MarkInterviewAttendanceAsync(int interviewId, bool isPresent);
    Task<bool> BulkMarkAttendanceAsync(List<MarkInterviewAttendanceDTO> attendances);
    Task<IEnumerable<InterviewGetDTO>> GetPresentInterviewsAsync(int? schoolId = null); // Get only present applicants
    Task<IEnumerable<InterviewGetDTO>> GetAbsentInterviewsAsync(int? schoolId = null); // Get absent applicants
    
    Task<IEnumerable<InterviewGetDTO>> GetAllInterviewsAsync(int? schoolId = null);
    Task<InterviewGetDTO?> GetInterviewByIdAsync(int interviewId);
    
    Task<bool> UpdateApplicationStatusAfterPaymentAsync(int interviewId);
    Task<ConvertApplicantToStudentResponseDTO> ConvertApplicantToStudentAsync(ConvertApplicantToStudentDTO dto);
    Task<SendCredentialsResponseDTO> SendStudentCredentialsAsync(SendCredentialsDTO dto);

    Task<Student?> ConvertApplicantToStudentAsync(int interviewId);
    
    Task<IEnumerable<InterviewGetDTO>> GetInterviewsByStatusAsync(ApplicationStatus status, int? schoolId = null);
    Task<IEnumerable<InterviewGetDTO>> GetScheduledInterviewsAsync(int? schoolId = null);
    Task<IEnumerable<InterviewGetDTO>> GetPassedInterviewsAsync(int? schoolId = null);
    Task<IEnumerable<InterviewGetDTO>> GetRejectedInterviewsAsync(int? schoolId = null);
    Task<IEnumerable<InterviewGetDTO>> GetFailedInterviewsAsync(int? schoolId = null);
    
    Task<(bool success, string message)> SendAdmissionPaymentLinkAsync(Applicants applicant, School school, int interviewId, string paymentPageUrl);
    Task<(bool success, string message)> SendInterviewScheduledEmailAsync(Applicants applicant, School school, Interview interview);
    Task<(bool success, string message)> SendInterviewRescheduledEmailAsync(Applicants applicant, School school, Interview interview, DateTime oldDateTime);
    Task<(bool success, string message)> SendStudentLoginCredentialsAsync(Student student, School school, string parentEmail, string password);
    Task<(bool success, string message)> SendPaymentConfirmationEmailAsync(Applicants applicant,School school,decimal amount,string paymentId,string orderId);

}