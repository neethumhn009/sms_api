using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentSuggestionDTO
{
    public class CreateParentSuggestionDTO
    {
       public string RecipientId { get; set; }
        public string? Subject { get; set; }
        public string Message { get; set; }
        public string ParentId { get; set; }
        [Required(ErrorMessage ="studentid is required")]
        public int? studentId { get; set; }
        //public string feedbacktype { get; set; }
        [Required]
        public int? academicyearid { get; set; }
        public category category { get; set; }
        [Required]
        public int SchoolId { get; set; }
        //public IFormFile? Attachments { get; set; }
    }
    public class SaveSuggestionReplyDTO
    {
        [Required]
        public int SuggestionId { get; set; }

        [Required(ErrorMessage = "Reply is required.")]
        public string SenderId { get; set; }
        public string Reply { get; set; } = null!;
    }

}
