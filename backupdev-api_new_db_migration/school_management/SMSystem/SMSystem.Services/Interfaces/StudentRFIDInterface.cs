using SMSystem.Entity.Models.TransportationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface StudentRFIDInterface
    {
        Task<List<StudentRFID>> GetAllAsync(int schoolId);
        Task<StudentRFID?> GetStudentRFIDByIdAsync(int id);
        Task<StudentRFID> CreateStudentRFIDAsync(StudentRFID _StudentRFID);
        Task<StudentRFID?> UpdateStudentRFIDAsync(int id, StudentRFID _StudentRFID);
        Task<string?> DeleteStudentRFIDAsync(int id);
        Task<StudentRFID?> GetByStudentIdAsync(int studentId);
    }
}
