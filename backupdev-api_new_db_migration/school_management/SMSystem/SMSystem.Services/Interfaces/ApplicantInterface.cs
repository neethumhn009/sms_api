using SMSystem.Entity.ModelDTO.ApplicantDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Interfaces
{
    public interface ApplicantInterface
    {
        Task<IEnumerable<ApplicantGetDTO>> GetAllApplicantsAsync(int? schoolId = null);
        Task<IEnumerable<ApplicantGetDTO>> GetShortlistedApplicantsAsync(int? schoolId = null);
        Task<IEnumerable<ApplicantGetDTO>> GetRejectedApplicantsAsync(int? schoolId = null);
        Task<IEnumerable<ApplicantGetDTO>> GetRevertedApplicantsAsync(int? schoolId = null);

        Task<Applicants> CreateApplicantAsync(Applicants applicant, IEnumerable<int> siblingStudentIds);

        Task<bool> UpdateApplicantStatusAsync(int applicantId, ApplicationStatus status, string? rejectionReason = null);

        Task<ApplicantGetDTO?> GetApplicantByIdAsync(int applicantId);

        Task<bool> UpdateApplicationFeePaymentAsync(int applicantId, string paymentId, string orderId,
            decimal amount, string paymentStatus, string? paymentMethod = null);

        Task<bool> UpdateAdmissionFeePaymentAsync(int applicantId, string paymentId, string orderId,
            decimal amount, string paymentStatus, string? paymentMethod = null);
        Task<(bool success, string message)> SendShortlistEmailAsync(Applicants applicant, School school);

        // Revert rejected applicant with reason
        Task<RevertRejectionResponseDTO> RevertRejectedApplicantAsync(RevertRejectionDTO dto);
    }
}

