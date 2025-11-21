using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StaffDTO
{
    public class GetStaffWorkExperiencebyIdDTO
    {
        public int Id { get; set; }
        public string Institute { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string? ExperienceFilePath { get; set; }
        
        public int staffId { get; set; }
        public string? StaffName { get; set; }
    }
}
