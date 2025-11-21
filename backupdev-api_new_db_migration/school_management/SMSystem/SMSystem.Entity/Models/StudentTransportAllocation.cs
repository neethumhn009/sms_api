using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DocumentFormat.OpenXml.Presentation;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{

    public class StudentTransportAllocation : BaseTimeEntry
    {
        [Key]
        public int AllocationId { get; set; }

        // Foreign Key to Student
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        public Gender Gender { get; set; }

        // Foreign Key to VehicleAssignment
        [ForeignKey("BusRoutes")]
        public int BusRouteId { get; set; }
        public BusRoutes? BusRoutes { get; set; }

        // Foreign Key to PickupPoint
        [ForeignKey("BoardingPoint")]
        public int? BoardingPointId { get; set; }
        public BoardingPoint? BoardingPoint { get; set; }

        public decimal? TravelDistance { get; set; }
        public decimal? AssignedTravelDistance { get; set; }

        // Date when the allocation was made
        [Required]
        public DateTime AllocationDate { get; set; }

        // Status of the allocation (active or inactive)
        [Required]
        public bool IsActive { get; set; } = true;
    }
}
