namespace SMSystem.Entity.ModelDTO.FeeCatalogDTO;

public record class GetFeeCatalogDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal MinimumDistanceRange { get; set; }
    public decimal MaximumDistanceRange { get; set; }
    public decimal Fee { get; set; }
}
