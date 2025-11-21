using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class OtherReference
    {
        
        [Key]
        public int ReferenceId { get; set; }
        [Required(ErrorMessage = "Reference Title is required.")]
        [RegularExpression(@"^(?=.*[a-zA-Z])[a-zA-Z0-9\s\-,'\.]+$",
        ErrorMessage = "Reference Title must include at least one alphabet and cannot consist only of numbers, zeros, or special characters.")]
        public string ReferenceTitle { get; set; }

        [Required(ErrorMessage = "Author name is required.")]
        [RegularExpression(@"^(?=.*[a-zA-Z])[a-zA-Z\s\-,'\.]+$",
            ErrorMessage = "Author name must include at least one alphabet and cannot consist only of numbers, zeros, or special characters.")]
        public string Author { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Class ID must be a positive integer.")]
        public int ClassId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Division ID must be a positive integer.")]
        public int DivisionId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Subject ID must be a positive integer.")]
        public int SubjectId { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public string? FileType { get; set; }
        public string? Thumbnail { get; set; } = string.Empty;
        public string? Link { get; set; } = string.Empty;
        public string? File { get; set; } = string.Empty;
        public int SchoolId { get; set; }
        //Navigation Property
        public School School { get; set; }
        public Class Class { get; set; } = null!;

        public Division Division { get; set; } = null!;
        public Subject Subject { get; set; } = null!;

    }
}
