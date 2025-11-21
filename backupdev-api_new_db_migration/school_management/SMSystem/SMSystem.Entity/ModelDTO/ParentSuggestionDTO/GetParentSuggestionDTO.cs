using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentSuggestionDTO
{
    public class GetParentSuggestionDTO
    {
        public int SuggestionId { get; set; }
        public string Recipient { get; set; }
        public string? RecipientName { get; set; }
        public string ParentId { get; set; }
        public int SchoolId { get; set; }
        public string? ParentName { get; set; }
        public string? StudentName { get; set; }
        public string? ClassName { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
        //public string? Attachments { get; set; }
        //public string? feedbacktype { get; set; }
        //public feedbackstatus feedbackstatus { get; set; }
        public int? academicyearId { get; set; }
        public category ?category { get; set; }
        public List<SuggestionReplyDTO> SuggestionReplies { get; set; } 
        public List<TeacherReplyDTO> TeacherReplies { get; set; } 


    }
   
    public class GetParentfeedbackDTO
    {
        public int SuggestionId { get; set; }
        public string Recipient { get; set; }
        //public string? RecipientName { get; set; }
        public string? Subject { get; set; }
        public string Message { get; set; }
        public string parentId { get; set; }
        public string? ParentName { get; set; }
        public int? studentId { get; set; }
        public string? studentname { get; set; }
        public int? classId { get; set; }
        public string? classname { get; set; }
        public int? divisionId { get; set; }
        public string? divisionname { get; set; }

        public int? AcademicYearId { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool? IsRead { get; set; }
        public category? category { get; set; }
        public string? ReplyStatus { get; set; }
        public string? ReplyMessage { get; set; }
        public DateTime? ReplyDate { get; set; }
    }

    public class SubjectInfoDTO
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public string SubjectType { get; set; } = string.Empty;
    }
    public class TeacherInfoDTO
    {
        public string TeacherId { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
    }


}
