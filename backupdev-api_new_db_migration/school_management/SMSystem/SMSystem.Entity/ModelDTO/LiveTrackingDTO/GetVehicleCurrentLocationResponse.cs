using System;

namespace SMSystem.Entity.ModelDTO.LiveTrackingDTO
{
    public class GetVehicleCurrentLocationResponse
    {
        public required decimal Latitude { get; set; }
        public required decimal Longitude { get; set; }
        public required DateTimeOffset Timestamp { get; set; }
        public decimal Speed { get; set; }
        public decimal Heading { get; set; }
        public bool HasValidLocation { get; set; }
    }
}