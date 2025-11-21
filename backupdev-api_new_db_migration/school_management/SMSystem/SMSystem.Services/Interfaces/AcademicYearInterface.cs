using SMSystem.Entity.ModelDTO.AcademicYearDTO;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.ModelDTO.StudentFeeDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface AcademicYearInterface
    {
        Task<List<AcademicYear>> GetAllAsync(int schoolId);
        Task<AcademicYear?> GetAcademicYearByIdAsync(int id);

        Task<AcademicYear> CreateAcademicYearAsync(AcademicYear _AcademicYear);
        Task<(AcademicYear selected, AcademicYear currentlyActive)> GetAcademicYearsForActivationAsync(int academicYearId, int schoolId);
        Task<AcademicYear> ActivateAcademicYearAsync(int academicYearId, int schoolId);
        Task<AcademicYear> DeactivateAcademicYearAsync(int academicYearId, int schoolId);
        Task<AcademicYear?> UpdateAcademicYearAsync(int id, AcademicYear _AcademicYear);

        Task<AcademicYear?> DeleteAcademicYearAsync(int id);
        Task<AcademicYear> GetAcademicYearWithFeeDetailsAsync(int academicYearId);

        Task<IList<GetStudentListByAcademicYearResponseDTO>> GetStudentListByAcademicYearAsync(int academicYearId, GetStudentListByAcademicYearRequestDTO requestDTO);
        Task<GetStudentDetailsByAcademicYearResponseDTO> GetStudentDetailsByAcademicYearAsync(int academicYearId, int studentId);
        Task<List<StudentPromotionHistoryDTO>> GetStudentsByPreviousClassAsync(PromotionFilterDTO filter);
        Task<StudentDetailsDTO?> GetStudentDetailsAsync(int studentId, int academicYearId);
        Task<List<StudentFeePaymentDTO>> GetStudentFeePaymentsAsync(int studentId, int academicYearId);
    }
}
