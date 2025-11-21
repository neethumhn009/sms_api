using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
    public class BoardingPoint
    {
        [Key]
        public int BoardingPointId { get; set; }
        [Required(ErrorMessage = "SchoolId is required.")]
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "BoardingPoint Name is required.")]
        public string BoardingPointName { get; set; }
        public string LocationDescription { get; set; }

        [Required(ErrorMessage = "State is required.")]
        public string State { get; set; }

        [Required(ErrorMessage = "District is required.")]
        public string District { get; set; }

        [Required(ErrorMessage = "Pincode is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be 6 digits.")]
        public string Pincode { get; set; }

        [Required(ErrorMessage = "GeoMethod is required.")]
        public string GeoMethod { get; set; }

        [Required(ErrorMessage = "Coordinates are required.")]
        public string Coordinates { get; set; }

        public School? School { get; set; }
        public ICollection<RouteBoardingPoint>? RouteBoardingPoints { get; set; }
        public ICollection<TransportAttendance>? TransportAttendance { get; set; }
        public ICollection<StudentTransportAllocation>? TransportAllocation { get; set; }



    }
}
