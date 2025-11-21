
namespace SMSystem.Entity.ModelDTO.LiveTrackingDTO
{
    public record SocketPushEventDto(
         int Id,
         int AccountId,
         int DeviceId,
         int EntityId,
         string UniqueId,
         string? VehicleNumber,
         DateTime Timestamp,
         DateTime InsertTime,
         decimal Longitude,
         decimal Latitude,
         decimal Speed,
         decimal Heading,
         decimal? Altitude,
         string? Rfid,
         bool IsSwiped,
         bool HasValidLocation
     );
}