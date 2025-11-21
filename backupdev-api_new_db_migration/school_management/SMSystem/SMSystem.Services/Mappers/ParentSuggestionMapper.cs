using SMSystem.Entity.ModelDTO.NoticeDTO;
using SMSystem.Entity.ModelDTO.ParentSuggestionDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ParentSuggestionMapper
    {
        public static GetParentSuggestionDTO ToGetParentSuggestion(this ParentSuggestion parentSuggestion)
        {
            // Ensure that navigation properties are loaded
            var parent = parentSuggestion.Parent;
            var student = parent?.ParentStudents?.Select(ps => ps.Student).FirstOrDefault();
            var studentName = student != null ? $"{student.FirstName} {student.LastName}" : string.Empty;
            var className = student?.Class?.Name ?? string.Empty;

            return new GetParentSuggestionDTO
            {
                SuggestionId = parentSuggestion.SuggestionId,
                Recipient = parentSuggestion.Recipient,
                RecipientName = parentSuggestion.RecipientName,
                ParentId = parentSuggestion.ParentId,
                
                ParentName = $"{parent?.FirstName}{(string.IsNullOrWhiteSpace(parent?.MiddleName) ? "" : " " + parent.MiddleName)} {parent?.LastName}",

                SchoolId = parentSuggestion.SchoolId,
                StudentName = studentName,
                ClassName = className,
                Subject = parentSuggestion.Subject,
                Message = parentSuggestion.Message,
                CreatedDate = parentSuggestion.CreatedDate,
              category=parentSuggestion.category,
              academicyearId=parentSuggestion.AcademicyearId

            };
        }

        public static ParentSuggestion ToCreateParentSuggestion(this CreateParentSuggestionDTO parentSuggestionDto)
        {
            return new ParentSuggestion
            {
                Recipient = parentSuggestionDto.RecipientId,
                Subject = parentSuggestionDto.Subject,
                Message = parentSuggestionDto.Message,
                ParentId = parentSuggestionDto.ParentId,
                SchoolId = parentSuggestionDto.SchoolId,
                category=parentSuggestionDto.category,
                StudentId=parentSuggestionDto.studentId,

                AcademicyearId=parentSuggestionDto.academicyearid,
            };
        }
        public static GetParentfeedbackDTO ToGetParentSuggestionDTO(this ParentSuggestion suggestion)
        {
            var parentName = suggestion.Parent != null
            ? string.Join(" ", new[] { suggestion.Parent.FirstName, suggestion.Parent.MiddleName, suggestion.Parent.LastName }
                .Where(part => !string.IsNullOrWhiteSpace(part)))
            : null;
            var student = suggestion.Student;

            var studentName = student != null
                ? string.Join(" ", new[] { student.FirstName, student.MiddelName, student.LastName }
                    .Where(part => !string.IsNullOrWhiteSpace(part)))
                : null;
            var firstreply = suggestion.SuggestionReply?.FirstOrDefault();
            
            return new GetParentfeedbackDTO
            {
                SuggestionId = suggestion.SuggestionId,
                Recipient = suggestion.Recipient,
              
                Subject = suggestion.Subject,
                Message = suggestion.Message,
                parentId=suggestion.ParentId,
                ParentName = parentName,
                studentId = student?.StudentId,
                studentname = studentName,
                classId = student?.ClassId ?? 0,
                classname = student?.Class?.Name,
                divisionId = student?.DivisionId ?? 0,
                divisionname = student?.Division?.Name,

                category = suggestion.category,
                IsRead=suggestion.IsRead,
                AcademicYearId=suggestion.AcademicyearId,
                CreatedDate = suggestion.CreatedDate,
                ReplyStatus = (suggestion.SuggestionReply != null && suggestion.SuggestionReply.Any())
            ? "true"
            : "false",
                ReplyMessage=firstreply?.Reply,
                ReplyDate=firstreply?.CreatedDate,
           
            };
        }
    }

}
