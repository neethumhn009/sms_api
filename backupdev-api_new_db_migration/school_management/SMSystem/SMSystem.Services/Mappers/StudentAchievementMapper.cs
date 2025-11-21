using DocumentFormat.OpenXml.Drawing.Diagrams;
using SMSystem.Entity.ModelDTO.AchievementDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class StudentAchievementMapper
    {
        public static StudentAchievementsDTO ToStudentAchievementsDTO(this List<StudentAchievement> achievements)
        {
            if (achievements == null || !achievements.Any())
                return null;

            var first = achievements.First();

            return new StudentAchievementsDTO
            {
                StudentId = first.students_id,
                StudentName = $"{first.students?.FirstName} {first.students?.MiddelName} {first.students?.LastName}".Trim(),
                SchoolId = first.schoolId ?? 0,
                SchoolName = first.School?.SchoolName,
                AcademicYearId = first.academicyearId ?? 0,
                AcademicYear = $"{first.AcademicYear?.StartDate:yyyy}-{first.AcademicYear?.EndDate:yyyy}",
                Achievements = achievements.Select(a => new AchievementDTO
                {
                    AchievementId = a.achievement_Id,
                    AchievementName = a.achievementName,
                    AchievementDetails = a.achievementdetails,
                    AchievementDate = a.achievementdate,
                    AchievementCertificates=a.AchievementCertificates,
                }).ToList()
            };
        }
    }
   
}

