using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.FeeAdjustmentDTO;

public record class GetFeeAdjustmentDto
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public string? RouteCode {get;set; }
    public string? RouteName { get; set; }
    public decimal AdjustmentValue { get; set; }
    public FeeAdjustmentType AdjustmentType { get; set; }
    public string? Remarks { get; set; }
}
