namespace SMSystem.Entity.ModelDTO.DriverManagementDTO
{
    public class StudentDetailsByDriverResponseDto
    {
        public required string StudentFullName { get; set; }
        public required string StudentPhoto { get; set; }
        public required string Class { get; set; }
        public required string Division { get; set; }
        public required string RouteNo { get; set; }
        public required string RouteName { get; set; }
        public required string PhoneNumber { get; set; }
        public required bool AttendanceStatus { get; set; }
    }
}
