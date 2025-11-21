using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AchievementDTO
{
    public class FilterAchievementDTO
    {
        public int AchievementId { get; set; }
        public string AchievementName { get; set; }
        public string AchievementDetails { get; set; }
        public DateOnly AchievementDate { get; set; }
        public string? AchievementCertificates { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int AcademicYearId { get; set; }
        public string AcademicYear { get; set; }
        public int SchoolId { get; set; }
        public string SchoolName { get; set; }
    }
}
