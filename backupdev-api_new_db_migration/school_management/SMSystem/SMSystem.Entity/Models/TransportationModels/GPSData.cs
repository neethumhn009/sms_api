using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models.TransportationModels
{
    public class GPSData : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        public string DeviceIMIENumber { get; set; }
        public string? RFIDNumber { get; set; }
        public bool IsSwiped { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? ActivityStatus { get; set; }
        public string? Timestamp { get; set; }
        public string? LocalTime { get; set; }

    }
}
