using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.LibraryManagement
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(255, ErrorMessage = "Title cannot be longer than 255 characters.")]
        public string? Title { get; set; }
        [Required]
        [StringLength(255, ErrorMessage = "Author cannot be longer than 255 characters.")]
        public string? Author { get; set; }
        [Required]
        [StringLength(25, ErrorMessage = "ISBN must be 13 characters or less.")]
        public string? ISBN { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal BookPrice { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "Genre cannot be longer than 255 characters.")]
        public string? Genre { get; set; } 
        [Range(1, int.MaxValue, ErrorMessage = "Total Count" + " must be a positive integer.")]
        public int TotalCount { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Available Count" + " must be a positive integer.")]
        public int AvailableCount { get; set; }
        public bool Status { get; set; }//  Current status of the book

        [Range(1900, 2100, ErrorMessage = "Year must be between 1900 and 2100.")]
        public int Year { get; set; }        
        public int SchoolId { get; set; }
        [ForeignKey("AcademicYear")]
        public int AcademicYearId { get; set; }
        public virtual AcademicYear? AcademicYear { get; set; }
        public School? School { get; set; }

      

        public ICollection<BorrowerTransactions> BorrowerTransactions { get; set; } 
    }

}

