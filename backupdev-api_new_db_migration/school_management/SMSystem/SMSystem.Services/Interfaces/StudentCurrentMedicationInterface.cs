using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface StudentCurrentMedicationInterface
    {
        Task<StudentCurrentMedication> CreatemedicationAsync(int studentId,StudentCurrentMedication medication);
        Task<List<StudentCurrentMedication>> GetMedicationsByStudentIdAsync(int studentId);
        Task<StudentCurrentMedication?> GetmedicationByIdAsync(int id);
        Task<StudentCurrentMedication?> DeletemedicationAsync(int id);
        Task<StudentCurrentMedication> UpdatemedicationAsync(int medicationId, StudentCurrentMedication medication);
        Task<List<StudentCurrentMedication>> GetAllMedicationsAsync(int schoolId);

    }
}
