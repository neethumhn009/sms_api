
using SMSystem.Entity.ModelDTO.AchievementDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class AchievementMapper
    {
        public static GetachievementDTO ToGetachievementDTO(this StudentAchievement studDTO)
        {
            return new GetachievementDTO
            {
                achievement_Id=studDTO.achievement_Id,
                academicyearId=studDTO.academicyearId,
                schoolId=studDTO.schoolId,
                students_id = studDTO.students_id,
                achievementName = studDTO.achievementName,
                achievementdetails = studDTO.achievementdetails,
                achievementcertificates=studDTO.AchievementCertificates,
                achievementdate=studDTO.achievementdate,
                studentName = $"{studDTO.students?.FirstName} " +
                $"{(string.IsNullOrEmpty(studDTO.students?.MiddelName) ? "" : studDTO.students.MiddelName + " ")}" +
                $"{studDTO.students?.LastName}".Trim(),
            };

        }
        public static StudentAchievement ToCreateachievementDTO(this CreateachievementDTO achievementDTO)
        {
            return new StudentAchievement
            {
                schoolId=achievementDTO.schoolId,
                academicyearId=achievementDTO.academicyearId,
                students_id=achievementDTO.studentId,
                achievementName = achievementDTO.achievementName,
                achievementdetails = achievementDTO.achievementdetails,
                achievementdate = achievementDTO.achievementdate,

            };
        }

        public static FilterAchievementDTO ToFilterAchievementDTO(this StudentAchievement achievement)
        {
            return new FilterAchievementDTO
            {
                AchievementId = achievement.achievement_Id,
                AchievementName = achievement.achievementName,
                AchievementDetails = achievement.achievementdetails,
                AchievementDate = achievement.achievementdate,
                AchievementCertificates = achievement.AchievementCertificates,
                StudentId = achievement.students_id,
                StudentName = $"{achievement.students?.FirstName} " +
                $"{(string.IsNullOrEmpty(achievement.students?.MiddelName) ? "" : achievement.students.MiddelName + " ")}" +
                $"{achievement.students?.LastName}".Trim(),
                AcademicYearId = achievement.academicyearId ?? 0,
                AcademicYear = achievement.AcademicYear != null
                ? $"{achievement.AcademicYear.StartDate:yyyy} - {achievement.AcademicYear.EndDate:yyyy}" // Format as "YYYY-YYYY"
                : "N/A",
                SchoolId = achievement.schoolId ?? 0,
                SchoolName = achievement.School?.SchoolName
            };
        }
    }
}
