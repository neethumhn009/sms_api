using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AchievementDTO
{
    public class ClasswithstudentsDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int DivisionId { get; set; } // Add DivisionId property
        public string DivisionName { get; set; } // Add DivisionName property
        public List<StudentDTO> Students { get; set; }
    }
    public class StudentDTO
{
    public int StudentId { get; set; }
    public string StudentName { get; set; }
    public int? RollNo { get; set; }
    public List<GetachievementDTOs> Achievements { get; set; } // Achievements list for the student
    
}
    public class GetachievementDTOs
    {
        public int achievement_Id { get; set; }
        public string achievementName { get; set; }
        public string achievementdetails { get; set; }
        public DateOnly achievementdate { get; set; }
       

    }
}
