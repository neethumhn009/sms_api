using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface DivisionInterface
    {
        // Each Class have different Divisions so getting all divisions by Class
        Task<IEnumerable<Division>> GetDivisionsAsync(int ClassId);
        Task<Division?> GetDivisionByIdAsync(int Id);
        Task<Division> CreateDivisionAsync(int ClassId, Division division);

        Task<Division?> UpdateDivisionAsync(int Id, Division division);

        Task<Division?> DeleteDivisionAsync(int Id);
    }
}
