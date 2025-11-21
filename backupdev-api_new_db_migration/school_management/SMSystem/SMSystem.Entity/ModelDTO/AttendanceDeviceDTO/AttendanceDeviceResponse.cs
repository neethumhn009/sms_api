namespace SMSystem.Entity.ModelDTO.AttendanceDeviceDTO
{
    public class AttendanceDeviceResponse
    {
        public int Id { get; set; }
        public required string Location { get; set; }
        public required string DeviceId { get; set; }
        public bool Status { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public int SchoolId { get; set; }
    }
}