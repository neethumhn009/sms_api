namespace SMSystem.Entity.ModelDTO.LiveTrackingDTO;

public record class VehicleDetailsCacheModelDto
{
    public int Id { get; set; }
    public string vehicleNumber { get; set; } = string.Empty;
    public string DeviceId { get; set; } = string.Empty;
}
