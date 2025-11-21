using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace SMSystem.Entity.ModelDTO.PaymentTypeDTO
{
    public class CreatePaymentTypeDTO
    {
        [Required(ErrorMessage = "Payment type name is required")]
        [RegularExpression(@"^[A-Za-z\s,&-]+$", ErrorMessage = "Name must contain only letters, spaces, commas, ampersands, and hyphens")]
        [MinLength(3, ErrorMessage = "Name can't be too short")]
        [MaxLength(150, ErrorMessage = "Name can't be too long")]
        [DefaultValue("required")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "school details is required")]
        [IntegerValidator]
        public int schoolId { get; set; }

        [RegularExpression(@"^[A-Za-z\s,&-]+$", ErrorMessage = "Payment Type must contain only letters, spaces, commas, ampersands, and hyphens")]
        [MinLength(3, ErrorMessage = "Type can't be too short")]
        [MaxLength(150, ErrorMessage = "Type can't be too long")]
        [DefaultValue("")]
        public string? Type { get; set; }

        [Required(ErrorMessage = "academicyear details is required")]
        [IntegerValidator]
        public int AcademicYearId { get; set; }
    }
}
