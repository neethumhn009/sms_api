using SMSystem.Entity.Models;


namespace SMSystem.Services.Interfaces
{
    public interface TimeSlotInterface
    {
        Task<List<TimeSlot>> GetAllAsync(int schoolId);
        Task<TimeSlot?> GetTimeSlotByIdAsync(int id);
        Task<TimeSlot> CreateTimeSlotAsync(TimeSlot _TimeSlot);
        Task<TimeSlot?> UpdateTimeSlotAsync(int id, TimeSlot _TimeSlot);
        Task<string?> DeleteTimeSlotAsync(int id);
    }
}
