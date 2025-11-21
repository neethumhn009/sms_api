using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StudentTransportation
{
    public class GetStudentTransportationDto
    {
        public int AllocationId { get; set; }
        public int StudentId { get; set; }
        public string? StudentCodePrefix { get; set; }
        public string? StudentCodeNumber { get; set; }
        public string? AdmissionNumber { get; set; }
        public string? StudentName { get; set; }
        public Gender? Gender { get; set; }
        public string? ClassName { get; set; }
        public string? DivisionName { get; set; }
        public string? ClassTeacherName { get; set; }
        public string? ClassTeacherContactNumber { get; set; }
        public string? ParentName { get; set; }
        public string? ParentContactNumber { get; set; }
        public string? BusRoute { get; set; }
        public string? BusRouteNumber { get; set; }

    }
}
