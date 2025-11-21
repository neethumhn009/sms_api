
namespace SMSystem.Entity.ModelDTO.TimeSlotDTO
{
    public class GetTimeSlotDTO
    {
        public int TimeSlotId { get; set; }
        public string? PeriodName { get; set; }
        public int SchoolId { get; set; }
        public int AcademicyearId { get; set; }
        public string? Description { get; set; }
        public TimeOnly TimeFrom { get; set; }
        public TimeOnly TimeTo { get; set; }
        public List<int> ClassIds { get; set; } = new List<int>();


    }
}
