using SMSystem.Entity.ModelDTO.StudentTransportation;
using SMSystem.Entity.ModelDTO.StudentTransportationDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class StudentTransportationMapper
    {
        public static StudentTransportAllocation ToAssignTransport(this AssignStudentToTransportation assignStudentToTransportation)
        {
            return new StudentTransportAllocation
            {
                StudentId = assignStudentToTransportation.StudentId,
                BusRouteId = assignStudentToTransportation.BusRouteId,
                BoardingPointId = assignStudentToTransportation.BoardingPointId,
                TravelDistance = assignStudentToTransportation.TravelDistance
            };
        }

        public static StudentTransportAllocation ToUpdateStudentTransport(this UpdateStudentTransportationDto assignStudentToTransportation)
        {
            return new StudentTransportAllocation
            {
                StudentId = assignStudentToTransportation.StudentId,
                BusRouteId = assignStudentToTransportation.BusRouteId,
                BoardingPointId = assignStudentToTransportation.BoardingPointId,
                TravelDistance = assignStudentToTransportation.TravelDistance
            };
        }

        public static GetStudentTransportationDto getStudentTransportationDto(this Student student)
        {
            return new GetStudentTransportationDto
            {
                StudentId = student.StudentId,
                AdmissionNumber = student.AdmissionPrefix + student.AdmissionNumber,
                StudentCodePrefix = student.StudentCodePrefix,
                StudentCodeNumber = student.StudentCodeNumber,
                StudentName = student.FirstName + " " + student.LastName,
                ClassName = student.Class?.Name ?? "N/A",
                DivisionName = student.Division?.Name ?? "N/A",
                BusRoute = student.StudentTransportAllocations?.BusRoutes?.RouteName ?? "No Route Allocated",
                BusRouteNumber = student.StudentTransportAllocations?.BusRoutes?.RouteNo ?? "No Route Number Allocated",
                Gender = student.Gender
            };
        }

    }
}
