using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class Examdetailsdto
    { public int examId { get; set; }
        public string ExamName { get; set; }
        public int? classId { get; set; }
        public string ClassName { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        //public string Duration { get; set; }
        public int SubjectCount { get; set; }
        public bool Exampublished { get; set; }
        //public int MaxMarks { get; set; }
    }

    public class SubmittedExamdetailsdto
    {
        public int examId { get; set; }
        public string ExamName { get; set; }
        public int? classId { get; set; }
        public string ClassName { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public int SubjectCount { get; set; }
        public List<DivisionInfo> Divisions { get; set; } = new();
        public int DivisionCount => Divisions.Count;
    }
    public class DivisionInfo
    {
        public int DivisionId { get; set; }
        public string? Name { get; set; }
        public bool ExamSubmission { get; set; }
        public bool? Exampublished { get; set; }

    }
    public class SubjectsExamDto
    {

        public string SubjectName { get; set; }
        public int SubjectId { get; set; }
        public int AcademicStageId { get; set; }

        public string SubjectTypeName { get; set; } = string.Empty;
        public DateOnly ExamDate { get; set; }
        public string ExamStartTime { get; set; }
        public string Duration { get; set; }
        public int? TotalMarks { get; set; }
        public int? MinimumMarks { get; set; }
    }
    public class ExamGroupedResponse
    {

        public string ExamName { get; set; }
        public int classId { get; set; }
        public string ClassName { get; set; }
        public bool IsPublished { get; set; }
        public List<SubjectsExamDto> Subjects { get; set; }
    }

    public class GroupedResponse
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public int classId { get; set; }
        public string ClassName { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public List<SubjectsExamDto> Subjects { get; set; }
    }


}
