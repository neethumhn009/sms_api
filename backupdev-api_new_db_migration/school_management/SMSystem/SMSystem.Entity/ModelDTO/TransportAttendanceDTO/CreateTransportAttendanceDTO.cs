using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TransportAttendanceDTO
{
    public class CreateTransportAttendanceDTO
    {
        [Required(ErrorMessage = "Attendance date is required.")]
        [CustomValidation(typeof(TransportAttendance), nameof(ValidateAttendanceDate))]
        public DateOnly Attendancedate { get; set; }
        public Boolean AttendanceStatus { get; set; } = true;

        public int studentid { get; set; }
        public int classid { get; set; }
        public int divisionid { get; set; }
        public int BusId { get; set; }
        public int RouteId { get; set; }
        public int PickupId { get; set; }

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
