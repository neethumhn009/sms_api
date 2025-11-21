using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class TransportAttendance
    {
        [Key]
        public int AttendanceId { get; set; }

        [Required(ErrorMessage = "Attendance date is required.")]
        [CustomValidation(typeof(TransportAttendance), nameof(ValidateAttendanceDate))]
        public DateOnly Attendancedate { get; set; }

        public bool Attendance { get; set; } = false;

        [Required(ErrorMessage = "Student ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Student ID.")]
        public int studentid { get; set; }

        [Required(ErrorMessage = "Class ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Class ID.")]
        public int classid { get; set; }

        [Required(ErrorMessage = "Division ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Division ID.")]
        public int divisionid { get; set; }

        [Required(ErrorMessage = "Bus ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Bus ID.")]
        public int BusId { get; set; }

        [Required(ErrorMessage = "Route ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Route ID.")]
        public int RouteId { get; set; }

        [Required(ErrorMessage = "Pickup ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Pickup ID.")]
        public int PickupId { get; set; }

        // Navigation properties (required to avoid null)
        [Required] public Student students { get; set; } = null!;
        [Required] public Class Classes { get; set; } = null!;
        [Required] public Division Divisions { get; set; } = null!;
        [Required] public VehicleManagement VehicleManagement { get; set; } = null!;
        [Required] public BusRoutes BusRoutes { get; set; } = null!;
        [Required] public BoardingPoint PickupPoint { get; set; } = null!;

        public static ValidationResult ValidateAttendanceDate(DateOnly attendancedate, ValidationContext context)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);
            DateOnly maxFutureDate = today.AddYears(1);   // Max 1 year in the future
            DateOnly maxPastDate = today.AddYears(-1);    // Max 1 year in the past

            if (attendancedate > maxFutureDate)
            {
                return new ValidationResult("Attendance date cannot be more than one year in the future.");
            }
            else if (attendancedate < maxPastDate)
            {
                return new ValidationResult("Attendance date cannot be more than one year in the past.");
            }
            return ValidationResult.Success;
        }
    }
}
