using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.OtherReferenceDTO
{
    public class CreateOtherReferenceDTO
    {
        public string ReferenceTitle { get; set; }
        public string Author { get; set; }
        [Required]
        public int ClassId { get; set; }
        [Required]
        public int DivisionId { get; set; }
        [Required]
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "School Id can't be null")]
        public int SchoolId { get; set; }
        public string? FileType { get; set; }
        public string? Link { get; set; }
        public IFormFile? Thumbnail { get; set; }
        public IFormFile? File { get; set; }
    }
}
