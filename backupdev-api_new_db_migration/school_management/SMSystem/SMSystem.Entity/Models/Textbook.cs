using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Textbook
    {
        [Key]
        public int TextbookId { get; set; }
        [Required(ErrorMessage = "Textbook Name is required.")]
        [MinLength(3, ErrorMessage = "Textbook Name must be at least 3 characters long.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Textbook Name cannot contain only numbers, special characters, or zeros.")]
        public string TextbookName { get; set; }

        [Required(ErrorMessage = "Author Name is required.")]
        [MinLength(3, ErrorMessage = "Author Name must be at least 3 characters long.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Author Name cannot contain only numbers, special characters, or zeros.")]
        public string Author { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Class ID must be a positive integer.")]
        public int ClassId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Division ID must be a positive integer.")]
        public int DivisionId { get; set; }
        public string? Thumbnail { get; set; } = string.Empty;
        public string? File { get; set; } = string.Empty;

        // Navigation property
        public Class Class { get; set; } = null!;

        public Division Division { get; set; } = null!;
        public int SchoolId { get; set; }
        //Navigation Property
        public School School { get; set; }
    }
}
