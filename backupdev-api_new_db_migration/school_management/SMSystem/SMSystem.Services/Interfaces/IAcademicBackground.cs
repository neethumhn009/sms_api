
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IAcademicBackground
    {
        Task<IEnumerable<AcademicBackground>> GetAllAsync();
        Task<AcademicBackground?> GetAcademicBackgroundByIdAsync(int Id);
        Task<AcademicBackground?> GetAcademicBackgroundByStudent(int StudentId); 
        Task<AcademicBackground> CreateAcademicBackgroundAsync(AcademicBackground academicBackground);
        Task<AcademicBackground?> UpdateAcademicBackgroundAsync(int Id, int StudentId,AcademicBackground academicBackground);
        Task<AcademicBackground?> DeleteAcademicBackgroundAsync(int Id, int StudentId);

    }
}
