using SMSystem.Entity.ModelDTO.TeacherSuggestionDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Mappers
{
    public static class TeacherSuggestionMapper
    {
        public static TeacherSuggestion ToTeacherSuggestionModel(this CreateTeacherSuggestionDTO dto, string recipientId)
        {
            return new TeacherSuggestion
            {
                TeacherId = dto.TeacherId,
                RecipientId = recipientId,
                Subject= dto.Subject,
                Message = dto.Message,
                CreatedDate = DateTime.Now,
                category = dto.category,
                AcademicyearId=dto.academicyearId,
                SchoolId=dto.schoolId
                
            };
        }
        public static GetTeacherSuggestionDTO ToGetTeacherSuggestionDTO(this TeacherSuggestion s)
        {
            string teacherName = s.Teacher != null
                ? string.Join(" ", new[] { s.Teacher.FirstName, s.Teacher.MiddleName, s.Teacher.LastName }
                    .Where(p => !string.IsNullOrWhiteSpace(p)))
                : "";

            string recipientName = s.Recipient != null
                ? string.Join(" ", new[] { s.Recipient.FirstName, s.Recipient.MiddleName, s.Recipient.LastName }
                    .Where(p => !string.IsNullOrWhiteSpace(p)))
                : "";
            var replymessage = s.RepliesToTeacherSuggestions?.FirstOrDefault();

            return new GetTeacherSuggestionDTO
            {
                Id = s.Id,
                TeacherId=s.TeacherId,
                TeacherName = teacherName,
                RecipientName = recipientName,
                Subject = s.Subject,
                Message = s.Message,
                
                CreatedDate = s.CreatedDate,
                IsRead = s.IsRead,
                AcademicYearId=s.AcademicyearId,
                schoolId=s.SchoolId,
                
                Category = s.category,
                ReplyStatus = (s.RepliesToTeacherSuggestions != null && s.RepliesToTeacherSuggestions.Any())
            ? "true"
            : "false",
                ReplyMessage=replymessage?.Reply,
                ReplyDate=replymessage?.CreatedDate,
            };
        }
        public static GetParentSuggestionDTO ToGetParentSuggestionteacherDTO(this ParentSuggestion s)
        {
            string parentName = s.Parent != null
                ? string.Join(" ", new[] { s.Parent.FirstName, s.Parent.MiddleName, s.Parent.LastName }
                    .Where(n => !string.IsNullOrWhiteSpace(n)))
                : "";

            return new GetParentSuggestionDTO
            {
                SuggestionId = s.SuggestionId,
                Subject = s.Subject,
                Message = s.Message,
                ParentName = parentName,
                
                Category = s.category,
                CreatedDate = s.CreatedDate,
                IsRead = s.IsRead
            };
        }
        public static GetTeacherparentSuggestionDTO ToDTO(this TeacherSuggestion s)

        {
            var firstReply = s.RepliesToTeacherSuggestions?.FirstOrDefault();

            return new GetTeacherparentSuggestionDTO
            {
                Id = s.Id,
                TeacherId=s.Teacher.Id,
                TeacherName = s.Teacher != null
                    ? string.Join(" ", new[] { s.Teacher.FirstName, s.Teacher.MiddleName, s.Teacher.LastName }
                        .Where(n => !string.IsNullOrWhiteSpace(n)))
                    : "Unknown",
                Subject = s.Subject,
                Message = s.Message,
                CreatedDate = s.CreatedDate,
                Category = s.category,
                IsRead=s.IsRead,
                AcademicyearId=s.AcademicyearId,
                schoolId=s.SchoolId,
                studentname = s.Student != null
    ? string.Join(" ", new[] {
        s.Student.FirstName,
        s.Student.MiddelName,
        s.Student.LastName
    }.Where(n => !string.IsNullOrWhiteSpace(n)))
    : null,
                replystatus = (firstReply != null) ? "true" : "false",
                ReplyMessage = firstReply?.Reply,
                ReplyDate = firstReply?.CreatedDate

            };
        }   
    }

}

