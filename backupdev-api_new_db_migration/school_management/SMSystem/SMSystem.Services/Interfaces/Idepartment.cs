//using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;
using SMSystem.Entity.ModelDTO.DepartmentDTO;


namespace SMSystem.Services.Interfaces
{
    public interface Idepartment
    {
        Task<Department> AddDepartmentAsync(CreateDTO dto);
        Task<IEnumerable<GetDto>> GetDepartmentsBySchoolIdAsync(int schoolId);
        Task<GetDto> GetDepartmentbyId(int Id);
        Task<GetDto> UpdatedepartmentAsync(int schoolId, int departmentId, UpdateDepartmentNameDTO dto);
        Task<bool> DeleteDepartmentAsync(int departmentId);
        Task<byte[]> GenerateDepartmentExcelAsync(int schoolId);

    }
}
