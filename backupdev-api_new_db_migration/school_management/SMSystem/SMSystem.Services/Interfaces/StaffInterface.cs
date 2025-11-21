using Microsoft.AspNetCore.Http;
using SMSystem.Entity.ModelDTO.StaffDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models;


namespace SMSystem.Services.Interfaces
{
    public interface StaffInterface
    {
        Task<Staff> CreateStaffAsync(Staff staff);
        Task<List<Staff>> GetAllStaffsAsync(int schoolId);
        Task<Staff?> GetStaffByIdAsync(int id);
        Task<Staff?> UpdateStaffByIdAsync(int id, Staff staff);
        Task<Staff?> DeleteStaffByIdAsync(int id);
        Task<int> GetTotalStaffCountAsync(int schoolId);
        Task<int> GetTotalTeacherCountAsync(int schoolId);
        Task<(int TotalStaffCount, int TotalTeacherCount)> GetTotalStaffAndTeacherCountAsync(int schoolId);
        Task<IEnumerable<Staff>> SearchStaffsAsync(StaffSearchDto searchDto);
        Task<string> HandleworkExpericeneSave(IFormFile file, Staff teacher);
        Task<List<StaffWorkexperience>> GetStaffWorkExperienceByStaffIdAsync(int staffId);
        Task<Staffworkhistory> CreateStaffwork(Staffworkhistory staff);
        Task<byte[]> GenerateStaffExcelAsync(int schoolId);

        Task<byte[]> GenerateStaffImportTemplateAsync(int schoolId);

        Task BulkImportStaffAsync(List<StaffImportDTO> staffList, int schoolId);




    }
}
