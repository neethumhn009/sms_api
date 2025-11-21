using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.TransportationModels;

namespace SMSystem.Entity.ModelDTO.RfidDTO
{
    public class RfidAssignmentRequest
    {
        [Required(ErrorMessage = "RFID ID is required")]
        [RfidDigitLength(8, 12, ErrorMessage = "RFID ID must be between 8 and 12 digits")]
        public long RfidId { get; set; }

        [Required(ErrorMessage = "Person ID is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Person ID must be between 1 and 50 characters")]
        public string PersonId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Person type is required")]
        public PersonType PersonType { get; set; }

        [DateWithinRange(60, 90)]
        public DateTime? StartDate { get; set; }

        [DateWithinRange(1, 90)]
        public DateTime? EndDate { get; set; }

    }
}