

namespace SMSystem.Entity.ModelDTO.LiveTrackingDTO
{
    public record VehicleTrackingDataDto
    (
        int VehicleId,
        string VehicleNumber,
        string? RegistrationNumber,
        decimal CurrentLatitude,
        decimal CurrentLongitude,
        decimal Speed,
        decimal Heading,
        DateTime LastUpdate,
        bool IsTracking,
        SocketPushEventDto? LatestEvent
    );
}