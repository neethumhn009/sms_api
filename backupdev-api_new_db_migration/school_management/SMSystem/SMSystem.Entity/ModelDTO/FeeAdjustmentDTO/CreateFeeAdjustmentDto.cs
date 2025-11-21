namespace SMSystem.Entity.ModelDTO.FeeAdjustmentDTO;

using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models.Shared;

public record class CreateFeeAdjustmentDto
{
    [Required]
    public int SchoolId { get; set; }
    [Required]
    public int RouteId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Adjustment Value must be a non-negative value.")]
    public decimal AdjustmentValue { get; set; }
    public FeeAdjustmentType AdjustmentType { get; set; }
    public string? Remarks { get; set; }

}
