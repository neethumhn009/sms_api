using SMSystem.Entity.ModelDTO.ClasstimetableDTO;
using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface ExamTimeTableInterface
    {

        //Task<List<ExamTimeTable?>> GetExamByClassAndDivisionAsync(int classId, int schoolId, int academicYearId);
        Task<ExamTimeTable> CreateExamAsync(CreateExam dto);
        Task<List<Examdetailsdto>> GetExamOverviewBySchoolIdAsync(int schoolId);
        Task<List<SubmittedExamdetailsdto>> GetSubmittedExamOverviewBySchoolIdAsync(int schoolId);
        Task<ExamGroupedResponse> GetExamDetailsByIdAsync(int examId);
        Task<List<GroupedResponse>> GetFilteredExamDetailsAsync(
    int schoolId,
    int academicYearId,
    int? classId,
    int? examId,
    int? subjectId,
    DateOnly? fromDate,
    DateOnly? toDate);


        //Task<List<Examsubjects>> AddExamSubjectsAsync(AddExamSubjectDTO addExamSubjectsDto);
        //public Task<Studentexamtabledto> GetStudentExamTimetableAsync(int studentId, int schoolId, int? examTypeId);


        ////Task<List<ClassTimetable>> GetTimetablesByClassIdAsync(int classId);
        Task<ExamTimeTable> GetExamsAsync();
        Task<List<ExamTimeTable>> GetExamsAsync2(List<int> examIds);
        Task<ExamTimeTable> UpdateExamAsync(int examId, CreateExam dto);
        Task<ExamTimeTable> PublishExamTimeTableAsync(int examId);

        //Task<ExamTimeTable> UpdateExamTimetableAsync(int examId, UpdateExam updateExamDto);
        //Task<List<UpdatedSubjectDetailsDTO>> UpdateclassExamTimetableAsync(int classId, int examId, List<updatesubjectrow> subjectDetails);
        //Task<List<ExamTimeTable>> GetAllExamsAsync(string adminid, int schoolId);
        ////Task<List<ExamTimeTable>> GetAdminCreatedExamsForTeacherAsync(string teacherId,int academicyearId,int schoolId);
        ////Task<List<ExamTimeTable>> GetAsync(int studentId,int academicyearId,int schoolId);
        ////Task<List<ExamTimeTable>> createexamsAsyncbyteacher(teachercreateexamdto createexamdto);
        //Task<ExamSubjectsDTO> GetSubjectsByExamIdAsync(int examId);

        ////Task<List<ExamTimeTable>> GetteachercreatedexamsAsync(string teacherId);
        ////Task<ExamTimeTable?> examtimetabledeleteAsync(int id);

        ////Task<bool> UpdateAdmitCardStatusAsync(int examId, bool isGenerateAdmitCard);
        ////Task<List<ExamTimeTable>> GetAllWithAdmitCardGeneratedAsync();
        ////Task<bool> UpdatePublishStatusAsync(int resultId, ExamTimeTable.Publish publishStatus);



        ////Task<ExamPublishResponse> PublishExamAsync(int classId, int examId, List<int> rowIds);


        ////Task<List<ExamTimeTable>> GetExamsWithResultsAsync();
        //Task<ExamTimeTable> GetExamWithDetailsAsync(int examId, int academicyearId);
        //Task<Dtailclassdtocs> GetExamDetailsclassAsync(int examId, int classId,int academicyearId);
        //Task<bool> UpdatePublishExamAsync(int examScheduleId, UpdatePublishExamDTO request);





        //// =================== Mobile API ===================


        //Task<List<ExamTimeTable>> MGetStudentExamAsync(int studentId, int schoolId);

        Task<List<Examsubjects>> GetExamSubjectsByDateRangeAsync(DateOnly startDate, DateOnly endDate, int? studentId = null);

        Task<List<Examsubjects>> GetExamSubjectsByClassAsync(int classId);

    }
}
