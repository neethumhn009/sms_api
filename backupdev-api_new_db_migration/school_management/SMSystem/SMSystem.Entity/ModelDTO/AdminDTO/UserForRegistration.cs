using Microsoft.OpenApi.MicrosoftExtensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.UserDTO
{
    public class UserForRegistration
    {
        [Required]
        [MaxLength(50)]
        public string Username { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Email is Required")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and Confirm Password doesnt match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
       // public bool rememember { get; set; }
    }
}
