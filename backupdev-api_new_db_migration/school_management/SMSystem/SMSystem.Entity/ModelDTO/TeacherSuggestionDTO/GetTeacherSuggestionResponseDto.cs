using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TeacherSuggestionDTO
{
    public class GetTeacherSuggestionResponseDto
    {
        public int Id { get; set; }
        public string ReceipientName { get; set; }
        public string TeacherName { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string feedbacktype { get; set; }
        public feedbackstatus feedbackstatus { get; set; }
        public string? AttachmentUrl { get; set; }
        public DateTime CreatedDate { get; set; }
    }
    public class GetTeacherSuggestionDTO
    {
        public int Id { get; set; }
        public string? TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string RecipientName { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }

        public DateTime CreatedDate { get; set; }
        public bool? IsRead { get; set; }
        public int? AcademicYearId { get; set; }
        public int? schoolId { get; set; }

        public category? Category { get; set; }
        public string? ReplyStatus { get; set; }
        public string? ReplyMessage { get; set; }
        public DateTime? ReplyDate { get; set; }
    }
    public class GetParentSuggestionDTO
    {
        public int SuggestionId { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string ParentName { get; set; }

        public category? Category { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool? IsRead { get; set; }
    }
    public class GetTeacherparentSuggestionDTO
    {
        public int Id { get; set; }
        public string? TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
        public category? Category { get; set; }
        public int? AcademicyearId { get; set; }
        public int? schoolId { get; set; }
        public bool? IsRead { get; set; }
        public string studentname { get; set; }
        public string? replystatus { get; set; }
        public string? ReplyMessage { get; set; }
        public DateTime? ReplyDate { get; set; }


    }
    public class ParentDetailsDTO
    {
        public string ParentId { get; set; }
        public string ParentName { get; set; }
    }
    public class TeacherDTO
    {
        public string TeacherId { get; set; }
        public string TeacherName { get; set; }
    }


}
