using System;

namespace SMSystem.Entity.ModelDTO.DeviceRFIDDTO
{
    public class DeviceAuthorizatioRequest
    {
        public required int vehicleId { get; set; }
        // public required string deviceId { get; set; }
        public required List<string> RFIDs { get; set; }
        public required string Action { get; set; }
    }
}