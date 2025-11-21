using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.AchievementDTO;
using SMSystem.Entity.Models; 

namespace SMSystem.Services.Interfaces
{
    public interface AchievementInterface
    {
        Task<StudentAchievement> Createachievementasync(StudentAchievement achievement);

        Task<List<StudentAchievement>> GetStudentsWithAchievementsByIdAsync(int studentId, int schoolId, int academicyearId);
        Task<List<teacherstudentachievementdto>> GetStudentsByTeachersIdAsync(string teacherId);
        Task<StudentAchievement?> UpdateAchievement(int acheivementId, StudentAchievement modelDto);

        Task<string?> DeleteAchievement(int acheivementId);
        Task<List<StudentAchievement>> GetStudentAchievementsAsync(int classId, int divisionId, int schoolId);
        Task<List<StudentAchievement>> GetStudentAchievementsByAcademicYearAsync(int classId, int divisionId, int academicYearId, int schoolId);

        Task<List<achievstudentDto>> GetStudentsByTeacherIdAsync(string teacherId);
        Task<List<studentnamedetail>> GetstudentIdclass(string studentname);






    }
}
