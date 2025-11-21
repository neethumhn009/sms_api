using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class updatesubjectrow
    {
        public int RowId { get; set; } // This will be used to identify the specific Examsubjects row
        public int SubjectId { get; set; }
        [ValidExamDate(ErrorMessage = "Exam Date must be between 5 years in the past and 5 years in the future.")]
        public DateOnly ExamDate { get; set; }  // Make sure it's a valid date format (e.g., "yyyy-MM-dd")
        [RegularExpression(@"^(0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)$", ErrorMessage = "Exam Start Time must be in the format hh:mm AM/PM.")]
        public string ExamStartTime { get; set; }
        [DurationFormat]
        public string Duration { get; set; }
        [Range(1, 200, ErrorMessage = "Exam Total Marks must be between 1 and 200.")]
        public int ExamTotalMarks { get; set; }
    }
    public class UpdatedSubjectDetailsDTO
    {
        public int RowId { get; set; }
        public int SubjectId { get; set; }
        public DateOnly ExamDate { get; set; }
        public string ExamStartTime { get; set; }
        public string Duration { get; set; }
        public int? ExamTotalMarks { get; set; }
    }
    public class ValidExamDateAttribute : ValidationAttribute
    {
        private readonly int _minYearsPast;
        private readonly int _maxYearsFuture;

        public ValidExamDateAttribute(int minYearsPast = 5, int maxYearsFuture = 5)
        {
            _minYearsPast = minYearsPast;
            _maxYearsFuture = maxYearsFuture;
        }

        public override bool IsValid(object value)
        {
            if (value is DateOnly examDate)
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                var minValidDate = today.AddYears(-_minYearsPast);
                var maxValidDate = today.AddYears(_maxYearsFuture);

                return examDate >= minValidDate && examDate <= maxValidDate;
            }
            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be between {DateOnly.FromDateTime(DateTime.Now).AddYears(-_minYearsPast)} and {DateOnly.FromDateTime(DateTime.Now).AddYears(_maxYearsFuture)}.";
        }
    }
    public class UpdatePublishExamDTO
    {
        public bool IsPublished { get; set; }
    }


}
