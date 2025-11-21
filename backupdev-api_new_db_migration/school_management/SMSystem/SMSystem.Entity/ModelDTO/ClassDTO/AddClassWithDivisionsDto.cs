using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ClassDTO
{
    public class AddClassWithDivisionsDto
    {
        [Required(ErrorMessage = "Class Name is required")]
        [RegularExpression(@"(?i)^(1[0-2]|[1-9]|I|II|III|IV|V|VI|VII|VIII|IX|X|XI|XII|PreKG|LKG|UKG|Playgroup|PG)$",
        ErrorMessage = "Class Name must be between 1 and 12, or 'I'–'XII', or 'LKG', 'UKG', 'PreKG', 'Playgroup', or 'PG'")]
        [DefaultValue("required")]
        public required string ClassName { get; set; }
        
        [StringLength(100, ErrorMessage = "Stream cannot be longer than 100 characters")]
        [RegularExpression(@"^(?!.*(.)\1{2})(?!.*\s{2})(?!.*\s$)(?!^\s)(?!.*[!@#$%^&*(),.?\""{}|<>]).*$",
                ErrorMessage = "Service title cannot contain unnecessary symbols, repeated characters, numbers, or leading/trailing spaces.")]
        [DefaultValue("")]
        public string? Stream { get; set; }

        [Required(ErrorMessage = "Division is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Division Name can only contain letters and spaces, no numbers or special characters allowed.")]
        [DefaultValue("required")]
        public required string DivisionName { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0")]
        [DefaultValue(0)]
        public int? Capacity { get; set; }

        [StringLength(100, ErrorMessage = "Location cannot be longer than 100 characters")]
        [RegularExpression(@"^(?!.*(.)\1{2})(?!.*\s{2})(?!.*\s$)(?!^\s)(?!.*[!@#$%^&*(),.?\""{}|<>]).*$",
                ErrorMessage = "Service title cannot contain unnecessary symbols, repeated characters, numbers, or leading/trailing spaces.")]
        [DefaultValue("")]
        public string? Location { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Room Number must be greater than 0")]
        [DefaultValue("")]
        public string? RoomNumber { get; set; }
        
        [DefaultValue("")]
        public required string TeacherId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "SchoolId must be greater than 0")]
        [DefaultValue(1)]
        public int SchoolId { get; set; }
    }

}
