using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ClassDTO;

public class UpdateAccessoryOfRoomDto
{
    public List<AccessoryDto> Accessories { get; set; }
}
public class UpdateAccessoryDTO
{
    [Required(ErrorMessage = "Accessory Id is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Accessory Id must be greater than 0")]
    public int AccessoryId { get; set; }
    
    [Required(ErrorMessage = "Accessory Name is required")]
    [MinLength(2, ErrorMessage = "Accessory Name must be at least 2 characters long.")]
    [MaxLength(100, ErrorMessage = "Accessory Name cannot exceed 100 characters.")]
    [RegularExpression(@"^[a-zA-Z\s]+(?:[a-zA-Z\s]*[a-zA-Z])?$", 
        ErrorMessage = "Accessory Name can only contain letters and spaces, no numbers or special characters allowed.")]
    public string AccessoryName { get; set; }
    
    [Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than or equal to 0")]
    public int Quantity { get; set; }
}
