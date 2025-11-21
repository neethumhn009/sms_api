using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface DesignationInterface
    {
        Task<Designation> CreateDesignationAsync(Designation _des);
        Task<List<Designation>> GetAllAsync(int schoolId);
        Task<Designation?> GetDesignationByIdAsync(int id);
        Task<Designation?> DeleteDesignationAsync(int id);
        Task<Designation?> UpdateDesignationAsync(int id, Designation _des);
        Task<byte[]> GeneratedesignationExcelAsync(int schoolId);
    }
}
