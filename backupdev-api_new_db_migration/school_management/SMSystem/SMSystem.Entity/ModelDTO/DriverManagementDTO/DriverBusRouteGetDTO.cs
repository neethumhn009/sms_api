namespace SMSystem.Entity.ModelDTO.DriverManagementDTO
{
    public class DriverBusRouteGetDTO
    {
        public int RouteId { get; set; }
        public string RouteNo { get; set; }
        public string RouteName { get; set; }
        public string RouteTimings { get; set; }
        public int TotalAssignedStudents { get; set; }
        public int BusId { get; set; }
        public string BusNumber { get; set; }
        public int BoardingPointCount { get; set; }
    }
}
