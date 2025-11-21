using SMSystem.Entity.ModelDTO.Homwork;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IHomework
    {

        Task<List<GetHomeworkDTO>> GetAllAsync(int schoolId,int academicyearId);
        Task<List<GetHomeworkDTO>> GetAllAsyncByTeacherId(string teacherId, int classId, int divisionId,int academicyearId);
        Task<List<GetHomeworkDTO>> GetAllActiveHomeworksAsyncByTeacherId(string teacherId, int classId, int divisionId, int subjectId);
        Task<List<GetHomeworkDTO>> GetAllOverdueHomeworksAsyncByTeacherId(string teacherId, int classId, int divisionId, int subjectId,int academicyearId);
        Task<List<GetHomeworkDTO>> GetHomeworkAsyncByTeacherIdByHomeworkId(string teacherId, int classId, int divisionId, int homeworkId);
        Task<List<StudentHomeworkDTO>> GetAllStudentsHomeworkByTeacherIdByHomeworkIdAsync(string teacherId, int classId, int divisionId, int homeworkId);
        //Task<List<StudentHomeworkDTO>> GetStudentHomeworksAsync(int studentId,int academicyearId);
        Task<ApiResponse> FilterHomeworkAsync(
     string teacherId,
     int? classId,
     int? divisionId,
     int? subjectId,
     string? descriptionKeyword,
     DateOnly? dueDate,
     int pageIndex,
     int pageSize);

        Task<Homework?> GetHomeworkByIdAsync(int id);
        Task<Homework> CreateHomeworkAsync(Homework _homework, string teacherId);
        Task<Homework?> UpdateHomeworkAsync(int id, Homework _homework);
        Task<Homework?> DeleteHomeworkAsync(int id);
        //Homework correction Model interface
        Task<List<GetHomeworkCorrectionDTO>> GetAllHomeworkCorrectionsAsync(int schoolId,int academicyearId);
        Task<HomeworkCorrection?> GetHomeworkCorrectionByIdAsync(int id);
        Task<List<GetHomeworkCorrectionDTO>> GetAllUploadHomeworksByTeacherIdAsync(string teacherId, int classId, int divisionId, int homeworkId);
        Task<List<GetHomeworkCorrectionDTO>> GetUploadHomeworksByStudentByTeacherIdAsync(string teacherId, int classId, int divisionId, int homeworkId);
        Task<List<GetHomeworkCorrectionDTO>> GetUploadHomeworksCorrectedByTeacherIdAsync(string teacherId, int classId, int divisionId, int homeworkId);
        Task<IEnumerable<NotSubmittedStudnetsDTO>> GetStudentsNotSubmittingHomeworkAsync(string teacherId, int classId, int divisionId, int homeworkId);
        Task<bool> SendHomeworkNotificationAsync(CreateNotificationDTO dto);

        Task<HomeworkCorrection?> UpdateHomeworkCorrectionAsync(HomeworkCorrection homeworkCorrection);
        Task<TeacherHomeworkCorrectionStatusDTO> GetHomeworkCorrectionStatusUpdateAsync(string teacherId, int homeworkCorrectionId);
        Task<bool> DeleteHomeworkCorrectionAsync(int id);

        //Student Side//
        Task<List<StudentHomeworkDTO>> GetStudentHomeworksAsync(int studentId, DateOnly? startDate = null, DateOnly? endDate = null);
        Task<List<StudentHomeworkDTO>> GetStudentHomeworksBySubjectIdAsync(int studentId, int subjectId,int academicyearId);
        Task<List<StudentHomeworkDTO>> GetNotSubmittingStudentHomeworksBySubjectIdAsync(int studentId, int subjectId,int academicyearId);
        Task<HomeworkCorrection> CreateHomeworkUploadAsync(HomeworkCorrection homeworkCorrection);
        Task<List<StudentStausDTO>> GetAllHomeworkCorrectionsStatusOfStudentAsync(int studentId);
        Task<List<StudentStausDTO>> GetAllHomeworkCorrectionsStatusOfStudentBySubjectIdAsync(int studentId, int subjectId);
        Task<List<GetHomeworkDTO>> SearchHomeworksAsyncByTeacherId(
       string teacherId,
       int classId,
       int divisionId,
       int subjectId,
       DateOnly dueDate,
       string text = null,
       string searchTerm = null,
       string sortBy = "DueDate", // Default sorting by DueDate
       bool ascending = true);

        Task<HomeworkSummaryResponseDTO> GetHomeworkStatsSummaryAsync(string teacherId, int classId, int divisionId);
        Task<HomeworkDetailDTO?> GetHomeworkDetailsAsync(int homeworkId);

        Task<List<StudentSubjectHomeworkCountDto>> GetStudentHomeworkCountAsync(int studentId);



    }
}
