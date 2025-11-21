using SMSystem.Entity.ModelDTO.BusMaintainsDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces;

public interface IBusMaintains
{

    Task<BusMaintains> AddBusMaintainsAsync(int schoolId,BusMaintains busMaintains);
    Task<List<BusMaintains>> GetAllBusMaintainsAsync(int schoolId, int? busId);
    Task<BusMaintains> GetBusMaintainsDetailsAsync(int maintainsId);
    Task<BusMaintains> UpdateBusMaintainsAsync(int schoolId,int maintainsId, BusMaintains busMaintains);
    Task<(string? result,bool isError)> DeleteBusMaintainsAsync(int maintainsId);
    Task<List<MonthlyBusExpenseDto>> GetMaintenanceAndFuelGraphData(int academicYearId, int busId);


}
