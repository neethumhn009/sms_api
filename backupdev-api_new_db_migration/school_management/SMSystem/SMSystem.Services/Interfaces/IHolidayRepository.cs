using System;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IHolidayRepository
    {
        Task<IEnumerable<Holiday>> GetAllAsync(int schoolId, CancellationToken cancellationToken);
        Task<Holiday?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Holiday?> GetByHolidayIdAsync(string holidayId, CancellationToken cancellationToken);
        Task<Holiday> CreateAsync(Holiday holiday, CancellationToken cancellationToken);
        Task<Holiday?> UpdateAsync(int id, Holiday holiday, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
        Task<bool> HolidayIdExistsAsync(string holidayId, CancellationToken cancellationToken);
        Task<IEnumerable<Holiday>> GetByTypeAsync(string type, CancellationToken cancellationToken);
        Task<IEnumerable<Holiday>> GetByDateRangeAsync(int schoolId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken);
        Task<IEnumerable<Holiday>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken);
        Task<byte[]> GenerateholidayExcelAsync(int schoolId);

    }
}