using SMSystem.Entity.CustomValidations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BookDTO
{
    public class TransactionContactCreateDTO
    {
        public int BookId { get; set; }
       // public String? BookName { get; set; }
      //  public string? BorrowerName { get; set; }
        public UsrIdDTO? UserId { get; set; } // Include UserIdDTO here
        [FutureOrTodayDate]
        public DateTime DueDate { get; set; }
        [Required]
        public int? schoolId { get; set; }
        [Required]
        public int? academicyearId { get; set; }
    }
}
