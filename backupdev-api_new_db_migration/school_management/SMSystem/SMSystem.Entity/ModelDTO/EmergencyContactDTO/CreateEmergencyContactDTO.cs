using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.CustomValidations;


namespace SMSystem.Entity.ModelDTO.EmergencyContactDTO
{
    public class CreateEmergencyContactDTO
    {
       
        public string? Name { get; set; } = null!;
       
        public string? Relationship { get; set; } = string.Empty;
        
        
        [DefaultValue("Apt. 202, Building 5")]
        public string? Address { get; set; } = string.Empty;
        //[EmailAddress(ErrorMessage = "Invalid Email Address")]

        public string? Email { get; set; } = string.Empty;
        
        
        public string? Mobile { get; set; }
        [Required]
        public int  StudentId { get; set; }
    }
}
