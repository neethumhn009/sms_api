namespace SMSystem.Entity.ModelDTO.GpsDTO;

public record class GetSwipedGPSDto
{
    public string DeviceIMEINumber { get; set; }
    public string CardNumber { get; set; }
    public bool IsSwiped { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string ActivityStatus { get; set; }
    public string Timestamp { get; set; }
    public string LocalTime { get; set; }

    public GPSStudentData StudentData { get; set; }
}

public record class GPSStudentData
{

    public string StudentName { get; set; }
    public string Class { get; set; }
    public string Division { get; set; }

}