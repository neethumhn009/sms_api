using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AchievementDTO
{
    public class teacherstudentachievementdto
    {
        public int AchievementId { get; set; }
        public int classId { get; set; }
        public string classname { get; set; }
        public int divisionId { get; set; }
        public string divisionname { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string Admissionprefix { get; set; }
        public string Admissionnumber { get; set; }
        public string Studentcodeprefix { get; set; }
        public string Studentcodenumber { get; set; }
        public string AchievementName { get; set; }
        public string AchievementDetails { get; set; }
        public DateOnly AchievementDate { get; set; }
        public string? AchievementCertificates { get; set; }
    }
}
