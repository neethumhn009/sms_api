using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface OtherReferenceInterface
    {
        Task<List<OtherReference>> GetAllAsync(int schoolId);
        Task<OtherReference?> GetOtherReferenceByIdAsync(int id);

        Task<OtherReference> CreateOtherReferenceAsync(OtherReference _reference);

        Task<OtherReference?> UpdateOtherReferenceAsync(int id, OtherReference _reference);

        Task<OtherReference?> DeleteOtherReferenceAsync(int id);
        Task<List<OtherReference>> GetByClassAndDivisionAsync(int classId, int divisionId, int schoolId);
    }
}
