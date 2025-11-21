using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SMSystem.Entity.ModelDTO.examcategory
{
    public class examcategoryDTO
    {
        [Required]
        [ExamCategoryValidation]
        public string Examcategory { get; set; }
        [Required]
        public int SchoolId { get; set; }
       
       

    }



    public class ExamCategoryValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string examCategory = value as string;

            // Check if input is null or whitespace
            if (string.IsNullOrWhiteSpace(examCategory))
            {
                return new ValidationResult("Exam category is required.");
            }

            // Check length
            if (examCategory.Length < 5 || examCategory.Length > 50)
            {
                return new ValidationResult("Exam category must be between 5 and 50 characters long.");
            }

            // Reject excessive repetition of the same character (e.g., "aaaaa")
            if (Regex.IsMatch(examCategory, @"(.)\1{4,}")) // Match 5 or more consecutive identical characters
            {
                return new ValidationResult("Exam category cannot contain excessive repetition of the same character.");
            }

            // Ensure input contains at least one vowel (basic check for meaningful word)
            if (!Regex.IsMatch(examCategory, "[aeiouAEIOU]"))
            {
                return new ValidationResult("Exam category must contain a valid input.");
            }



            if (!Regex.IsMatch(examCategory, @"(Exam|MidTerm|Final|Assessment|Periodic|Test|Term)", RegexOptions.IgnoreCase))
            {
                return new ValidationResult("Exam category must include valid keywords like 'Exam', 'MidTerm', or 'Final'.");
            }


            return ValidationResult.Success;
        }

    }
}
