using SMSystem.Entity.ModelDTO.SpcResultRemarkDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcResultRemarkInterface
    {
        Task<SpcStudentProgressResultRemark> CreateRemarkAsync(SpcStudentProgressResultRemark dto);
        Task<List<SpcStudentProgressResultRemark>> GetRemarksAsync(int studentId, int academicYearId);
        Task<SpcStudentProgressResultRemark> UpdateRemarkAsync(UpdateSpcResultRemarkDto dto);
        Task<bool> DeleteRemarkAsync(int id);
        Task<bool> ExistsAsync(int studentId, int yearId);



    }
}
