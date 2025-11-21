using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.DivisionDTO
   
{
    public class CreateDivisionDTO
    {
        [Required(ErrorMessage = "Division Name can't be null or empty")]
        public required string Name { get; set; }
    }
}
