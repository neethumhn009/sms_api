using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class PaymentType
    {
        public int PaymentTypeId { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = " Name cannot be longer than 50 characters.")]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(50, ErrorMessage = " Type cannot be longer than 50 characters.")]
        public string Type { get; set; } = null!;
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public AcademicYear AcademicYear { get; set; }
        public School School { get; set; }
        //public ICollection<FeeType> FeeType { get; set; }

    }
}
