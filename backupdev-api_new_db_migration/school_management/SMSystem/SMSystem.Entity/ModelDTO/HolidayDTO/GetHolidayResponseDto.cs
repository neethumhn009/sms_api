using System;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.HolidayDTO
{
    public class GetHolidayResponseDto
    {
        public int Id { get; set; }
        public string HolidayId { get; set; } = string.Empty;
        public string HolidayName { get; set; } = string.Empty;
        public HolidayType Type { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Remarks { get; set; }
    }
    public class exportholidayDTO
    {   
        public string holidayId { get; set; }
        public string holidayname { get; set; }
        public HolidayType holidaytype { get; set; }
        public DateTime startdate { get; set; }
        public DateTime enddate { get; set; }
        public string remarks { get; set; }
    }
}