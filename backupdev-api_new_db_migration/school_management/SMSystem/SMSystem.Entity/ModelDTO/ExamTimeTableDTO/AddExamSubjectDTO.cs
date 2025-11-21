using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using System.Globalization;
namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class AddExamSubjectDTO
    {
        public int ExamId { get; set; }
        public int? academicyearId { get; set; }
        public List<ClassExamDetailsDTO> Classes { get; set; } // List of Classes with their subject details
    }
    public class ClassExamDetailsDTO
    {
        public int ClassId { get; set; } // Class Identifier
        public List<ExamSubjectDetailsDTO> Subjects { get; set; } // List of Subjects for the Class
    }
    public class ExamSubjectDetailsDTO
    {
        [Required(ErrorMessage = "subject is required.")]
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Exam Date is required.")]
        public DateOnly ExamDate { get; set; }

        
        [RegularExpression(@"^(0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)$", ErrorMessage = "Exam Start Time must be in the format hh:mm AM/PM.")]
        public string ExamStartTime { get; set; }

        [DurationFormat]
        public string TotalDuration { get; set; }




        [Range(1, 200, ErrorMessage = "Exam Total Marks must be between 1 and 200.")]
        public int ExamTotalMarks { get; set; }
        

    }
    public class DurationFormatAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            string duration = value.ToString().Trim();
            TimeSpan parsedDuration;

            // Regex patterns for validation
            var patterns = new[]
            {
            @"^([1-9]|1[0-9]|2[0-4])\s*hours?$", // Matches "1 hour" to "24 hours"
            @"^([1-9]|1[0-9]|2[0-4])\s*hour$",   // Matches "1 hour" (singular form)
            @"^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$" // Matches "00:00" to "23:59"
        };

            // Check and convert "X hours" or "X hour" to TimeSpan
            if (Regex.IsMatch(duration, patterns[0], RegexOptions.IgnoreCase) ||
                Regex.IsMatch(duration, patterns[1], RegexOptions.IgnoreCase))
            {
                // Extract the numeric value
                var match = Regex.Match(duration, @"^([1-9]|1[0-9]|2[0-4])", RegexOptions.IgnoreCase);
                if (match.Success && int.TryParse(match.Value, out int hours))
                {
                    parsedDuration = TimeSpan.FromHours(hours);
                    return ValidationResult.Success; // Valid input
                }
            }

            // Validate "HH:mm" format
            if (Regex.IsMatch(duration, patterns[2]))
            {
                if (TimeSpan.TryParseExact(duration, "hh\\:mm", CultureInfo.InvariantCulture, out parsedDuration))
                {
                    return ValidationResult.Success; // Valid input
                }
            }

            return new ValidationResult("Invalid duration format. Use '2 hours', '2 hour', or 'HH:mm' (e.g., '09:00', '23:59').");
        }
    }
}


