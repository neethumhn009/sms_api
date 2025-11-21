using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.TeacherSuggestionDTO
{
    public class CreateTeacherSuggestionDTO
    {
        public List<string> RecipientIds { get; set; } = new();

        public string TeacherId { get;set; }
        public string Subject { get; set; }

        public string Message { get; set; }
        public category category { get; set; }
        [Required]
        public int? academicyearId { get; set; }
        [Required]
        public int? schoolId { get; set; }
        public int? studentId { get; set; }
        //public IFormFile? AttachmentFile {  get; set; }
    }
    


}
