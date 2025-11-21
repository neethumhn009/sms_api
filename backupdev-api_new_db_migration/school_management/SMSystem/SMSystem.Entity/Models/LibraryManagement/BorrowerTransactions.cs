using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models.LibraryManagement
{
    public class BorrowerTransactions
    {

        [Key]
        public int TransactionId { get; set; } 
        public string? TeacherId { get; set; } 
        public Teacher Teacher { get; set; } = null!;

        public int? StaffId { get; set; } 
        public Staff Staff { get; set; } = null!;
        
        public int? StudentId { get; set; } // Change here to int?
        public Student Student { get; set; } = null!;
        [ForeignKey("AcademicYear")]
        public int? academicyearId { get; set; }
        public virtual AcademicYear AcademicYear { get; set; }
        [ForeignKey("School")]
        public int? schoolId { get; set; }
        public virtual School School { get; set; }
        [Required]
        [StringLength(255, ErrorMessage = "Name cannot be longer than 255 characters.")]
        public string? BorrowerName { get; set; } 
        [Required]
        public int BookId { get; set; } 
        [Required(ErrorMessage = "Borrowed Date is required.")]
        public Book Books { get; set; } = null!;

        [NotMapped]
        public string? BookName => Books?.Title;

        [DataType(DataType.Date)]
        public DateTime BorrowDate { get; set; } 

        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }        


        [DataType(DataType.Date)]
        public DateTime OverDueDate { get; set; }


        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }

      
        [Column(TypeName = "decimal(18,2)")]
        public decimal FineAmount { get; set; }

        


    }
}
