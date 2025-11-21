using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AchievementDTO
{
    public class StudentAchievementsDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int SchoolId { get; set; }
        public string SchoolName { get; set; }
        public int AcademicYearId { get; set; }
        public string AcademicYear { get; set; }
        public List<AchievementDTO> Achievements { get; set; }
    }
    public class AchievementDTO
    {
        public int AchievementId { get; set; }
        public string AchievementName { get; set; }
        public string AchievementDetails { get; set; }
        public DateOnly AchievementDate { get; set; }
        public string?AchievementCertificates { get; set; }
    }
}
