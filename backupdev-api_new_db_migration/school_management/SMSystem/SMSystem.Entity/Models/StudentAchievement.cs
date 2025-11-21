using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class StudentAchievement
    {
        [Key] 
        public int achievement_Id { get; set; }
        public int? schoolId { get; set; }
        public int? academicyearId { get; set; }
        public string achievementName { get; set; }
        public string achievementdetails { get; set; }
        public DateOnly achievementdate { get; set; }
        public int students_id { get; set; }   
        public string? AchievementCertificates { get; set; }
        //Navigation property


        public Student students { get; set; }   
        public AcademicYear AcademicYear { get; set; }
        public School School { get; set; }  
            
    }
}
