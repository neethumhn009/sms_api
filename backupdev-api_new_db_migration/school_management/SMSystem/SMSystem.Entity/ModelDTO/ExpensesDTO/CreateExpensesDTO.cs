using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ExpensesDTO
{
    public class CreateExpensesDTO
    {

        [Required(ErrorMessage = "Supplier Name is required.")]
        [RegularExpression(@"^(?=.*[A-Za-z])[a-zA-Z0-9\s.'@\-_\/(),]+$", ErrorMessage = "Supplier Name must contain at least one letter.")]
        public string? SupplierName { get; set; }

        [Required]
        public int Amount { get; set; }
        public string? Status { get; set; }
        public DateOnly Date { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [MinLength(5, ErrorMessage = "Description must be at least 5 characters long.")]
        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }
        [Required]
        public int AcademicYearId { get; set; }
        [Required]
        public int schoolId { get; set; }

    }
}
