using SMSystem.Entity.ModelDTO.TimeSlotDTO;
using SMSystem.Entity.Models;


namespace SMSystem.Services.Mappers
{
    public static class TimeSlotMapper
    {
        public static GetTimeSlotDTO ToGetTimeSlotDTO(this TimeSlot timeDTO)
        {

            return new GetTimeSlotDTO
            {
                TimeSlotId = timeDTO.TimeSlotId,
                PeriodName = timeDTO.PeriodName,
                Description = timeDTO.Description,
                TimeFrom = timeDTO.TimeFrom,
                TimeTo = timeDTO.TimeTo,
                SchoolId = timeDTO.SchoolId,
                ClassIds = timeDTO.TimeSlotClasses.Select(tc => tc.ClassId).ToList(),
                AcademicyearId = timeDTO.AcademicyearId,
            };
        }
        public static TimeSlot ToCreateTimeSlotDTO(this CreateTimeSlotDTO TimeDTO)
        {

            return new TimeSlot
            {
                PeriodName = TimeDTO.PeriodName,
                Description = TimeDTO.Description,
                TimeFrom = TimeDTO.TimeFrom,
                TimeTo = TimeDTO.TimeTo,
                SchoolId = TimeDTO.SchoolId,
                TimeSlotClasses = TimeDTO.ClassIds.Select(classId => new TimeSlotClass { ClassId = classId }).ToList(),
                AcademicyearId = TimeDTO.AcademicyearId,
            }; 
        }
    }
}
