using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SMSystem.Entity.ModelDTO.TextbookDTO
{
    public class CreateTextbookDTO
    {
        [Required(ErrorMessage = "Textbook Name is required.")]
        [MinLength(3, ErrorMessage = "Textbook Name must be at least 3 characters long.")]
        [RegularExpression(@"^(?![0-9]+$)(?![0]+$)(?![\W_]+$)[A-Za-z0-9\s&\-\.,'()]+$",
    ErrorMessage = "Textbook Name cannot contain only numbers, special characters, or zeros.")]

        [DefaultValue("required")]
        public string TextbookName { get; set; }

        [Required(ErrorMessage = "Author Name is required.")]
        [MinLength(3, ErrorMessage = "Author Name must be at least 3 characters long.")]
        [RegularExpression(@"^(?![0-9]+$)(?![\W_]+$)[A-Za-z\s\.\-']+$",
    ErrorMessage = "Author Name can contain letters, spaces, dots, hyphens, or apostrophes, but not only numbers or special characters.")]
        [DefaultValue("required")]
        public string Author { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }

        [Required(ErrorMessage = "School Id can't be null")]
        public int SchoolId { get; set; }
        public IFormFile? Thumbnail { get; set; }
        [Required]
        public IFormFile? File { get; set; }
    }
}
