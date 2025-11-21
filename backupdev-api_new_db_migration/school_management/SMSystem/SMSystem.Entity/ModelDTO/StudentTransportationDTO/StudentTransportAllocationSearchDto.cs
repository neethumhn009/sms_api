using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.StudentTransportationDTO
{
    public class StudentTransportAllocationFilterDto
    {
        [Required(ErrorMessage ="School details must be present")]
        public int SchoolId { get; set; }
        public string? StudentFirstName { get; set; }
        public string? StudentLastName { get; set; }
        public string? AdmissionNumber { get; set; }
        public string? StudentCode { get; set; }
        public string? BusRouteName { get; set; }
        public string? BusRouteNo { get; set; }
        public string? ClassName { get; set; }
        public string? DivisionName { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? AllocationDateFrom { get; set; }
        public DateTime? AllocationDateTo { get; set; }
    }
}
