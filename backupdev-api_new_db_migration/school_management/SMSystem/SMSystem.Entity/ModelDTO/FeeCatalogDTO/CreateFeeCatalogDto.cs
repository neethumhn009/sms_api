namespace SMSystem.Entity.ModelDTO.FeeCatalogDTO;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public record class CreateFeeCatalogDto
{
    [Required]
    public int SchoolId { get; set; }

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9 .,\-()/\\]+$", ErrorMessage = "Invalid characters in Title.")]
    [DefaultValue("required")]
    public string Title { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Minimum Distance Range must be a non-negative value.")]
    public decimal MinimumDistanceRange { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Maximum Distance Range must be a non-negative value.")]
    public decimal MaximumDistanceRange { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Fee must be a non-negative value.")]
    public decimal Fee { get; set; }
}
