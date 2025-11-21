using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SMSystem.Entity.Models.Studentresults;

namespace SMSystem.Services.Interfaces
{
    public interface ResultInterface
    {
        Task<List<Student>> GetStudentsByClassAndDivisionAsync(int classId, int divisionId);
        Task<List<GradeMark>> GetGradesByExamIdAsync();
        Task<Result> CreateResultWithStudentMarksAsync(CreateresultsDTO createResultsDTO);
        Task<List<Result>> GetFilteredResultsAsync(int classId, int divisionId, int examTypeId, int schoolId, int academicyearId);
        Task<Resultgradebookdto> GetGradebookForStudentAsync(string teacherId, int studentId, int examId);
        //Task<bool> UpdatePublishStatusAsync(int resultId, Result.PublishExam publishStatus);
        Task<StudentResultPublish> PublishResultAsync(ResultPublishStatusDto dto);
        Task<List<StudentResultPublish>> BulkPublishResultAsync(BulkResultPublishDto dto);
        Task<StudentResultSubmission> SubmitResultAsync(SubmissionStatusUpdateDTO dto);
        Task<List<StudentMarkDTO>> GetSubjectMarksForStudentsAsync(int classId, int divisionId, int examTypeId, int subjectId, int academicyearId);
        Task<Studentresults> UpdateStudentMarksAsync(UpdateStudentMarksDTO updateStudentMarksDTO);
        Task<Result?> UpdateResultAsync(UpdateStudentResultsDTO dto);
        Task<List<Result>> GetFilteredResultsByStudentAsync(int studentId, int schoolId, int academicyearId);
        Task<List<resultSubjectDTO>> GetSubjectsByTeacherClassAsync(string teacherId, int classId, int divisionId);
        Task<List<Result>> GetFilteredResultsByStudentAsync(int studentId, int schoolId, int academicyearId, int? examId);
        Task< SubjectPerformanceDTO?> GetSubjectPerformanceAsync(string teacherId, int classId, int divisionId, int subjectId, int schoolId, int month, int year);

        Task<DashboardSubjectPerformanceDTO?> GetDashboardSubjectPerformanceAsync(
       string teacherId, int classId, int divisionId, int subjectId, int schoolId, int month, int year);



    }
}
