using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace SMSystem.Entity.ModelDTO.EventDto
{
    public class CreateEventDTO
    {
        public string Title { get; set; }
        [DateNotInFarFuture(YearsAhead = 5, ErrorMessage = "Event date cannot be more than 5 years in the future.")]
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        public TimeOnly? EndTime { get; set; } // ⏰ Optional End Time
        public string Description { get; set; }

        [Required(ErrorMessage = "School Id can't be null")]
        public int SchoolId { get; set; }
    }
    public class EventDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateOnly Date { get; set; }
        public string? Time { get; set; }
        public string? EndTime { get; set; } // ⏰ Optional End Time
        public string Status { get; set; }  // "Upcoming" or "Completed"
    }
    public class DateNotInFarFutureAttribute : ValidationAttribute
    {
        public int YearsAhead { get; set; } = 5; // Default limit = 5 years

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateOnly date)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var maxDate = today.AddYears(YearsAhead);

                if (date > maxDate)
                {
                    return new ValidationResult(ErrorMessage ?? $"Date cannot be more than {YearsAhead} years in the future.");
                }
            }

            return ValidationResult.Success!;
        }
    }
}
