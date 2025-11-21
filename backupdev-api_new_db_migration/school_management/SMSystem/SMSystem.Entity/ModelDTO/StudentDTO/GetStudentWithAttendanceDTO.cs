using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class GetStudentWithAttendanceDTO
    {
        public GetStudentDTO Student { get; set; } // Existing student details
        public string AttendanceStatus { get; set; } // A
    }
    public class StudentExamDTO
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public DateOnly? ExamStartDate { get; set; }
        public DateOnly? ExamEndDate { get; set; }
        public int? TotalMarks { get; set; }
        public int? TotalAchievedMarks { get; set; }
        public decimal? TotalPercentage { get; set; }

        //  Submission Info
        public bool IsSubmitted { get; set; }
        public DateTime? SubmissionDate { get; set; }

        //  Publication Info
        public bool IsResultPublished { get; set; }
        public DateTime? ResultPublishedDate { get; set; }
    }
}
