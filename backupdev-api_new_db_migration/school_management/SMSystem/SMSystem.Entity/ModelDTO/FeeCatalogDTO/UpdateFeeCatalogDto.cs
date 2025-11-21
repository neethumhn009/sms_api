using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.FeeCatalogDTO;

public record class UpdateFeeCatalogDto
{
    [Required]
    [RegularExpression(@"^[a-zA-Z0-9 .,\-()/\\]+$", ErrorMessage = "Invalid characters in DistanceSlab.")]
    [DefaultValue("required")]
    public string Title { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Minimum Distance Range must be a non-negative value.")]
    public decimal MinimumDistanceRange { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Maximum Distance Range must be a non-negative value.")]
    public decimal MaximumDistanceRange { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Fee must be a non-negative value.")]
    public decimal Fee { get; set; }
}
