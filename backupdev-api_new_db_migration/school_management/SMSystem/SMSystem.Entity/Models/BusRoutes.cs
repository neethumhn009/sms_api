using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class BusRoutes
    {
        [Key]
        public int RouteId { get; set; }

        [Required(ErrorMessage = "Route number is required.")]
        [StringLength(10, ErrorMessage = "Route number cannot exceed 10 characters.")]
        public string? RouteNo { get; set; }


        [Required(ErrorMessage = "Route Name is required.")]
        [StringLength(100, ErrorMessage = "Route Name cannot exceed 100 characters.")]
        public string? RouteName { get; set; }


        [Required(ErrorMessage = "VehicleId is required.")]
        public int VehicleId { get; set; }



        [StringLength(20, ErrorMessage = "Bus number cannot exceed 20 characters.")]
        [NotMapped]
        public string? BusNo { get; set; } // Not mapped directly in the database



       
        [Required(ErrorMessage = "Driver ID is required.")]
        public string DriverId { get; set; }

        [StringLength(50, ErrorMessage = "Driver name cannot exceed 50 characters.")]

        [NotMapped]
        public string? DriverName { get; set; } // Not mapped directly in the database
        
        public string? CaretakerId { get; set; }

        public int TotalAssignedStudents { get; set; }
        public int RemainingCapacity { get; set; }


        [Required(ErrorMessage = "Route timings are required.")]
        public string? RouteTimings { get; set; }


        [NotMapped]
        public string? SchoolName { get; set; }
        public int schoolId { get; set; }
        public School? School { get; set; }

        public VehicleManagement? VehicleManagement { get; set; }
        //public Caretaker? Caretaker { get; set; }
        [ForeignKey("DriverId")]
        public Applicationuser? Driver { get; set; }

        [ForeignKey("CaretakerId")]
        public Applicationuser? Caretaker { get; set; }

        public ICollection<TransportAttendance>? TransportAttendance { get; set; }
        public ICollection<ParentPickup>? ParentPickup { get; set; }
        public ICollection<RouteBoardingPoint>? RouteBoardingPoints { get; set; }
        public virtual ICollection<FeeAdjustment>? FeeAdjustments { get; set; }


    }
}
