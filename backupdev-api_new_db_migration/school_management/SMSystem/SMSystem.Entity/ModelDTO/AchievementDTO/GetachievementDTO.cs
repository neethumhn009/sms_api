using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AchievementDTO
{
    public class GetachievementDTO
    {
        public int achievement_Id { get; set; }
        public int? academicyearId { get; set; }
        public int? schoolId { get; set; }

        public string achievementName { get; set; }
        public string achievementdetails { get; set; }
        public DateOnly achievementdate { get; set; }
        public string? achievementcertificates { get; set; }
        public int students_id { get; set; }
        
        public string studentName { get; set; }
       

    }
}
