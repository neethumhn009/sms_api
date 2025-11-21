using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.ModelDTO.examcategory;
using System.Text.RegularExpressions;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO


{
    public class CreateExam

    {
        [Required(ErrorMessage = "Exam Name is required.")]
        [ExamValidation]
        public string? ExamName { get; set; }
        [Required(ErrorMessage = "SchoolId is required.")]
        public int SchoolId { get; set; }
        //public string? CreatedById { get; set; }
        [Required(ErrorMessage = "AcademicYearId is required.")]
        public int? AcademicYearId { get; set; }
        [Required(ErrorMessage = "ClassId is required.")]
        public int? ClassId { get; set; }
        [Required(ErrorMessage = "FromDate is required.")]
        public DateOnly? FromDate { get; set; }
        [Required(ErrorMessage = "ToDate is required.")]
        public DateOnly? ToDate { get; set; }
        public List<CreateExamSubjectDTO> ExamSubjects { get; set; }
    }
    public class CreateExamSubjectDTO
    {
        [Required(ErrorMessage = "Examdate is required.")]
        public DateOnly ExamDate { get; set; }
        [Required(ErrorMessage = "ExamStartTime is required.")]
        [RegularExpression(@"^((0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)|([01]?[0-9]|2[0-3]):[0-5][0-9])$",
        ErrorMessage = "Time must be in format HH:mm or HH:mm AM/PM.")]
        public string? ExamStartTime { get; set; }
        [Required(ErrorMessage = "Duration is required.")]
        [RegularExpression(@"^(\d{1,2}:\d{2})$|^(\d{1,2}\s?(hour|hr|h)s?\s?(\d{1,2}\s?(minute|min|m)s?)?)$",
    ErrorMessage = "Duration must be in the format HH:mm or 'X hour(s) Y minute(s)'.")]
        public string? Duration { get; set; }
        [Required(ErrorMessage = "Total marks are required.")]
        [Range(1, 999, ErrorMessage = "Total marks must be between 1 and 999.")]
        public int? ExamTotalMarks { get; set; }
        [Required(ErrorMessage = "Minimum marks are required.")]
        [Range(1, 999, ErrorMessage = "Minimum marks must be between 1 and 999.")]
        public int? ExamMinimumMarks { get; set; }
        [Required(ErrorMessage = "subjectId is required.")]
        public int SubjectId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ExamMinimumMarks.HasValue && ExamTotalMarks.HasValue && ExamMinimumMarks > ExamTotalMarks)
            {
                yield return new ValidationResult(
                    $"Minimum marks ({ExamMinimumMarks}) cannot be greater than total marks ({ExamTotalMarks}).",
                    new[] { nameof(ExamMinimumMarks) }
                );
            }
        }
    }

    public class ExamValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string examCategory = value as string;

            // Check if input is null or whitespace
            if (string.IsNullOrWhiteSpace(examCategory))
            {
                return new ValidationResult("Exam Name is required.");
            }

            // Check length
            if (examCategory.Length < 5 || examCategory.Length > 50)
            {
                return new ValidationResult("Exam Name must be between 5 and 50 characters long.");
            }

            // Reject excessive repetition of the same character (e.g., "aaaaa")
            if (Regex.IsMatch(examCategory, @"(.)\1{4,}")) // Match 5 or more consecutive identical characters
            {
                return new ValidationResult("Exam Name cannot contain excessive repetition of the same character.");
            }

            // Ensure input contains at least one vowel (basic check for meaningful word)
            if (!Regex.IsMatch(examCategory, "[aeiouAEIOU]"))
            {
                return new ValidationResult("Exam Name must contain a valid input.");
            }



            if (!Regex.IsMatch(examCategory, @"(Exam|MidTerm|Final|Assessment|Periodic|Test|Term)", RegexOptions.IgnoreCase))
            {
                return new ValidationResult("Exam Name must include valid keywords like 'Exam', 'MidTerm', or 'Final'.");
            }


            return ValidationResult.Success;
        }



    }
}
