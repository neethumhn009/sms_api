using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class EmergencyContact
    {
        [Key]
        public int EmergId { get; set; } // Primary key
        [Required]
        [StringLength(255, ErrorMessage = "Name cannot be longer than 255 characters.")]
        public string? Name { get; set; } = null!;
        [Required]
        [StringLength(255, ErrorMessage = "Relationship cannot be longer than 255 characters.")]
        public string ?Relationship { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Address cannot be longer than 255 characters.")]
        public string? Address { get; set; } = string.Empty;
        [Phone(ErrorMessage = "Invalid mobile number")]
        public string? Mobile { get; set; }

        
        public string? Email { get; set; } = string.Empty;

        public int StudentId { get; set; } // Foreign key for Student
        

        // Navigation properties
        
        public Student Students { get; set; } = null!;
    }
}
