
namespace SMSystem.Entity.ModelDTO.DeviceManagementDTO
{
    public class GetDeviceManagementDTO
    {
        public int Id { get; set; }
        public string DeviceId { get; set; }
        public int VehicleId { get; set; }
        public string VehicleCode { get; set; }
        public int SchoolId { get; set; }
        public int? SlNo { get; set; }
        public string? Model { get; set; }
        public string? IMEI { get; set; }
        public string? SimNumber { get; set; }
    }
}
