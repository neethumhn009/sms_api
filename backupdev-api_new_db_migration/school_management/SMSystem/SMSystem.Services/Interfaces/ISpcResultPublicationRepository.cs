using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcResultPublicationRepository
    {
        Task<SpcStudentProgressResultPublication> CreateAsync(SpcStudentProgressResultPublication entity);
        Task<SpcStudentProgressResultPublication?> GetByParentIdAsync(string parentId, int? studentId, int? academicYearId);

    }
}
