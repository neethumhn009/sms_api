using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class Getclassresult
    {   public int ResultId { get; set; }
        public string ClassName { get; set; }
        public string DivisionName { get; set; }
        public string ExamTypeName { get; set; }
        public string AcademicYear { get; set; } // Include Academic Year
        public string SchoolName { get; set; }
        public int SchoolId { get; set; }
       
        public string SchoolEmail { get; set; }
        public string SchoolPhone { get; set; }
        public string SchoolAddress { get; set; }
        public string SchoolCity { get; set; }
        public string SchoolPincode { get; set; }
        public string SchoolLogoPath { get; set; }
        public List<StudentDTO> Students { get; set; }
    }
    public class StudentDTO
    {
        public int StudentId { get; set; }
        public string? AdmissionPrefix { get; set; }
        public string? AdmissionNumber { get; set; }
        public string? ProfileImageName { get; set; }

        public string StudentName { get; set; }
        public int? RollNo { get; set; }
        public string? Gender { get; set; }

        public List<ExamSubjectDTO> Exams { get; set; } // Grouped exam data
    }

    public class ExamSubjectDTO
    {
        public int ExamTypeId { get; set; }
        public string ExamName { get; set; }
        public int TotalMarks { get; set; }
        public int TotalMaximimMarks { get; set; }
        public string? OverallGrade { get; set; }

        public DateOnly? Examfromdate { get; set; }
        public DateOnly? Examtodate { get; set; }
        public bool IsSubmitted { get; set; }
        public bool IsPublished { get; set; }

        public List<SubjectMarkDTO> Subjects { get; set; }
    }


    public class SubjectMarkDTO
    {
        public string SubjectName { get; set; }
        public int? ExamMaximimMarks { get; set; }
        public string WrittenMarks { get; set; }
        public string? PracticalMarks { get; set; }
        public string? InternalMarks { get; set; }
        public string? VivaMarks { get; set; }
        public decimal? TotalSubjectMark { get; set; }
        public string Grade { get; set; }
        public string ResultStatus { get; set; }
        public bool? IsGradebookGenerated { get; set; }

    }
    public class SubjectPerformanceDTO
    {
        public int TotalStudents { get; set; }
        public int studentsAverageCount { get; set; }
        public int studentsGoodCount { get; set; }
        public int studentsExcellentCount { get; set; }

        public double AveragePercent { get; set; }
        public double GoodPercent { get; set; }
        public double ExcellentPercent { get; set; }
    }

}
