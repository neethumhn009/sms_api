using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StaffDTO
{
    public class GetStaffWorkExperienceDTO
    {
        public int ExperienceId { get; set; }
        public string Institute { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; } // Nullable for ongoing roles
        public string ExperienceDocumentString { get; set; }
    }
}
