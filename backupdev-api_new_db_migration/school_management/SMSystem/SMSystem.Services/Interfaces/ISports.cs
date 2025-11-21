using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface ISports
    {
        Task<IEnumerable<Sport>> GetAllSportsAsync(int schoolId);
        Task<Sport?> GetSportByIdAsync(int Id);
        Task<Sport> CreateSportAsync(Sport sport);

        Task<Sport?> UpdateSportAsync(int Id, Sport sport);

        Task<Sport?> DeleteSportAsync(int Id);
    }
}
