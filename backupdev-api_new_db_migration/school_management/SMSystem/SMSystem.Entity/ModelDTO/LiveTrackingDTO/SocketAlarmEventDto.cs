

namespace SMSystem.Entity.ModelDTO.LiveTrackingDTO
{
    public record SocketAlarmEventDto
    (
        int Id,
        int AlertType,
        int DeviceId,
        string? Rfid,
        decimal Latitude,
        decimal Longitude,
        DateTime Timestamp,
        string UniqueId,
        bool HasValidLocation
    );
}