using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SMSystem.Entity.Models
{
    public class PickupPoint
    {
        [Key]
        public int PickupId { get; set; }

        public int SchoolId { get; set; }

        private string _locationName;
        private string _address;

        [Required(ErrorMessage = "Location Name is required.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Location Name contains invalid characters.")]
        public string LocationName
        {
            get => _locationName;
            set => _locationName = NormalizeString(value);
        }

        [Required(ErrorMessage = "Address is required.")]
        [RegularExpression(@"^[a-zA-Z0-9\s,.-]+$", ErrorMessage = "Address contains invalid characters.")]
        public string Address
        {
            get => _address;
            set => _address = NormalizeString(value);
        }

        public int BusId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Number of Students must be at least 1.")]
        public int NumberOfStudents { get; set; }

        public School? School { get; set; }
        public VehicleManagement? Vehicle { get; set; }
        public ICollection<TransportAttendance>? TransportAttendance { get; set; }
        public ICollection<ParentPickup>? ParentPickup { get; set; }

        public static string NormalizeString(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;

            // Trim leading and trailing spaces, and replace multiple spaces with a single space
            return Regex.Replace(input.Trim(), @"\s{2,}", " ");
        }
    }
}
