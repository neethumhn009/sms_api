using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ClassDTO
{
    public class AccessoryDto
    {
        [Required(ErrorMessage = "Accessory Name is required")]
        [MinLength(2, ErrorMessage = "Accessory Name must be at least 2 characters long.")]
        [MaxLength(100, ErrorMessage = "Accessory Name cannot exceed 100 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+(?:[a-zA-Z\s]*[a-zA-Z])?$", 
            ErrorMessage = "Accessory Name can only contain letters and spaces, no numbers or special characters allowed.")]
        public required string AccessoryName { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than or equal to 0")]
        [DefaultValue("0")]
        public int Quantity { get; set; }
        
        [StringLength(50, ErrorMessage = "Unit Type cannot exceed 50 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]*$", ErrorMessage = "Unit Type can only contain letters and spaces.")]
        public string? UnitType { get; set; }
    }
}
