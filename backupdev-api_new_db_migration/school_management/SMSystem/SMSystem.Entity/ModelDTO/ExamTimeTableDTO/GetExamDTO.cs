using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SMSystem.Entity.Models.ExamTimeTable;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class GetExamDTO
    {
        public int ExamId { get; set; }
        public string? ExamName { get; set; }
        public int SchoolId { get; set; }
        public string? CreatedById { get; set; }
        public int? AcademicYearId { get; set; }
        public int? ClassId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public bool ExamPublished { get; set; }
        public List<ClassInfoDTO> ExamSubjects { get; set; }




    }
    public class ClassInfoDTO
    {  public int ExamsubjectId {get;set;}
        public DateOnly ExamDate { get; set; }
        public string? ExamStartTime { get; set; }
        public string? Duration { get; set; }
        public int? ExamTotalMarks { get; set; }
        public int? ExamMinimumMarks { get; set; }
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public string? SubjectType { get; set; }
    }
    //public class SubjectExamDetailsDTO
    //{
    //    public int Id { get; set; }
    //    public int SubjectId { get; set; }
    //    public string SubjectName { get; set; }
    //    public DateOnly ExamDate { get; set; }
    //    public string ExamStartTime { get; set; }
    //    public string ExamEndTime { get; set; }
    //    public string TotalDuration { get; set; }
    //    public int ExamTotalQuestions { get; set; }

    //    public int ExamTotalMarks { get; set; }
    //    public int ExamMinimumMarks { get; set; }

    //}

}
