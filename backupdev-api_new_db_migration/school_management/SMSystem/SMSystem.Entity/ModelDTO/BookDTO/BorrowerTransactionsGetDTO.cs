using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BookDTO
{
    public class BorrowerTransactionsGetDTO
    {
        public int TransactionId { get; set; }
        public string? BorrowerName { get; set; } 
        public int BookId { get; set; }
        public String? BookName { get; set; }
        
        public string? ISBN { get; set; }
        public string? Author { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime OverDueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal FineAmount { get; set; }
        public string? TeacherId { get; set; }
        public int? StaffId { get; set; }
        public int? StudentId { get; set; }
        public int? schoolId { get; set; }
        public int? academicyearId { get; set; }


    }
}
