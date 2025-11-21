using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace SMSystem.Entity.ModelDTO.StudentTransportationDTO
{
    public class AssignStudentToTransportation
    {
        [Required(ErrorMessage = "Student Details Can't be null")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Id must be a valid integer.")]
        [DefaultValue("0")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Bus Routes Details Can't be null")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Id must be a valid integer.")]
        [DefaultValue("0")]
        public int BusRouteId { get; set; }

        [Required(ErrorMessage = "Pickup Point Details Can't be null")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Id must be a valid integer.")]
        [DefaultValue("0")]
        public int BoardingPointId { get; set; }

        [Precision(9, 6)]
        public decimal TravelDistance { get; set; }
        public string RFIDNumber { get; set; } = string.Empty;
        public int SchoolId { get; set; }

    }
}
