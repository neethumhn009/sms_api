using System.ComponentModel.DataAnnotations;


namespace SMSystem.Entity.ModelDTO.TimeSlotDTO
{
    public class CreateTimeSlotDTO
    {
        public string? PeriodName { get; set; }
        public int SchoolId { get; set; }
        public int AcademicyearId { get; set; }
        public string? Description { get; set; }

        [Required(ErrorMessage = "Time is required.")]
        public TimeOnly TimeFrom { get; set; }
        public TimeOnly TimeTo { get; set; }

        [Required(ErrorMessage = "Time is required.")]
        public List<int> ClassIds { get; set; } = new List<int>();
    }
}
