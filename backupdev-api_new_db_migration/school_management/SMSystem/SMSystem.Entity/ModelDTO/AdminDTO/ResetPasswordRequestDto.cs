using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.AdminDTO;

public record class ResetPasswordRequestDto
{
    [Required]
    public string Email { get; set; } = string.Empty;
}
