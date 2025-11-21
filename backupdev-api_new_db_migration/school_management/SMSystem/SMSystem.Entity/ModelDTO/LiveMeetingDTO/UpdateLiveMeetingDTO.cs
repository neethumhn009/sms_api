using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.LiveMeetingDTO
{
    public class UpdateLiveMeetingDTO
    {
        [Required(ErrorMessage = "Meeting ID is required.")]
        public int MeetingId { get; set; }

        public bool IncludeTeachers { get; set; }

        public bool IncludeParents { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Date is required.")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Start time is required.")]
        public TimeOnly StartTime { get; set; }

        [Required(ErrorMessage = "End time is required.")]
        public TimeOnly EndTime { get; set; }

        public string? CreatedBy { get; set; }

        [Required(ErrorMessage = "Meeting status is required.")]
        public Status MeetingStatus { get; set; }

        [Url(ErrorMessage = "The meeting link must be a valid URL (e.g., https://meet.google.com/abc-defg-hij).")]
        [RegularExpression(@"^(https?:\/\/)?([\w\-]+(\.[\w\-]+)+)([\/\w\-\.~:?#[\]@!$&'()*+,;=%]*)?$",
            ErrorMessage = "The meeting link format is invalid. Example of a valid link: https://meet.google.com/abc-defg-hij")]
        public string? MeetingLink { get; set; }

        public int ClassId { get; set; }

        public int DivisionId { get; set; }

        [Required(ErrorMessage = "Academic year is required.")]
        public int AcademicYearId { get; set; }

        [Required(ErrorMessage = "School ID is required.")]
        public int SchoolId { get; set; }

        // Custom validation to ensure at least one participant type is selected
        public bool HasParticipants()
        {
            return IncludeTeachers || IncludeParents;
        }
    }
}