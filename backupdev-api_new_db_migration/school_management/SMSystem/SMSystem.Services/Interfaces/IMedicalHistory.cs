using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IMedicalHistory
    {
        Task<List<MedicalHistory>> GetStudentMedicalHistoryAsync(int studentId);
        Task<MedicalHistory> GetMedcalHistoryDetails(int medicalHistoryId);
        Task<MedicalHistory> CreateMedcalHistory(int studentId, MedicalHistory medicalHistory);
        Task<MedicalHistory> UpdateMedcalHistory(int medicalHistoryId, MedicalHistory medicalHistory);
        Task<string?> DeleteMedicalHistoryAsync(int id);
    }
}
