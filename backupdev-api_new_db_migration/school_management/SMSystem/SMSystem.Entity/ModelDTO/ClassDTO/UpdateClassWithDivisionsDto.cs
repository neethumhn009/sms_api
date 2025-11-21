using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ClassDTO
{
    public class UpdateClassWithDivisionsDto
    {
        [Required(ErrorMessage = "Class Id is required")]
        [DefaultValue("required")]
        public int ClassId { get; set; }

        [Required(ErrorMessage = "Class Name is required")]
        [RegularExpression(@"^(1[0-2]|[1-9]|[Ll][Kk][Gg]|[Uu][Kk][Gg]|[A-Za-z][0-9]{1,2})$", ErrorMessage = "Class Name must be an integer between 1 and 12, 'LKG', 'UKG', or alphanumeric format like 'A1', 'B2', etc.")]
        [DefaultValue("required")]
        public required string ClassName { get; set; }

        [StringLength(100, ErrorMessage = "Stream cannot be longer than 100 characters")]
        [RegularExpression(@"^(?!.*(.)\1{2})(?!.*\s{2})(?!.*\s$)(?!^\s)(?!.*[!@#$%^&*(),.?\""{}|<>]).*$",
                ErrorMessage = "Service title cannot contain unnecessary symbols, repeated characters, numbers, or leading/trailing spaces.")]
        [DefaultValue("")]
        public string? Stream { get; set; }

        
        [Required(ErrorMessage = "Division Id is required")]
        [DefaultValue("required")]
        public int DivisionId { get; set; }

        [Required(ErrorMessage = "Division is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Division Name can only contain letters and spaces, no numbers or special characters allowed.")]
        [DefaultValue("required")]
        public required string DivisionName { get; set; }

        [StringLength(100, ErrorMessage = "Location cannot be longer than 100 characters")]
        [RegularExpression(@"^(?!.*(.)\1{2})(?!.*\s{2})(?!.*\s$)(?!^\s)(?!.*[!@#$%^&*(),.?\""{}|<>]).*$",
                ErrorMessage = "Service title cannot contain unnecessary symbols, repeated characters, numbers, or leading/trailing spaces.")]
        [DefaultValue("")]
        public string? Location { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Room Number must be greater than 0")]
        [DefaultValue("")]
        public string? RoomNumber { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0")]
        [DefaultValue(0)]
        public int? Capacity { get; set; }

        [DefaultValue("")]
        public  string TeacherId { get; set; }
    }

}
