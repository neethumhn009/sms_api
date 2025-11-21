using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SocialContactDTO
{
    public class CreateSocialContactDTO
    {

        [Required]
        [RegularExpression(@"^[A-Za-z]+( [A-Za-z]+)*$", ErrorMessage = "Contact Name must contain only letters and a single space between words")]
        [StringLength(100, ErrorMessage = "Contact Name cannot be long input")]
        public string ContactName { get; set; }

        [Required]
        public string Description { get; set; }

        [Required(ErrorMessage = "Mobile Number can't be null")]
        [Phone(ErrorMessage = "Enter a valid Mobile Number")]
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Mobile Number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]
        public string MobileNumber { get; set; }
        [Required]
        public int StudentId { get; set; }
        [Required]
        public int? SchoolId { get; set; }
    }
}
