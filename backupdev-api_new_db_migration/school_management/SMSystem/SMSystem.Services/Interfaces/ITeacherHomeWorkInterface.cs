using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Interfaces
{
    public interface ITeacherHomeWorkInterface
    {
        Task<string?> ValidateHomeworkAsync(int classId,int divisionId);
        Task<TeacherHomeWork> AddHomeworkAsync(TeacherHomeWork teacherhomework);
        Task<List<TeacherHomeWork>> GetHomeworkByTeacherAsync(string teacherId);
        Task<HomeworkWithStudentStatusDTO> GetHomeworkWithStudentStatus(int homeworkId);
        Task<bool> UpdateOrInsertReviewStatusAsync(int homeworkId, int studentId, string teacherId, TeacherHomeWorkReviewStatus reviewStatus, string remark);
        Task<bool> SendNotificationAsync(SendNotificationDTO dto);
        Task<bool> DeleteHomeworkAsync(int homeworkId);
        Task<List<GetTeacherHomeWorkDTO>> GetFilteredHomeworksAsync(int? classId, int? divisionId, string? subject, string? description, DateTime? dueDate);
        Task<bool> UpdateHomeworkAsync(UpdateTeacherHomeworkDTO dto);
        Task<List<StudentHomeworkSubmissionsDTO>> SearchStudentHomeworkAsync(
           string? studentName,
           TeacherHomeworkStatus? status,
           TeacherHomeWorkReviewStatus? reviewStatus);
        Task<GetStudentHomeworkDetails?> GetStudentHomeworkDetailsAsync(int homeworkId, int studentId);


    }
}
