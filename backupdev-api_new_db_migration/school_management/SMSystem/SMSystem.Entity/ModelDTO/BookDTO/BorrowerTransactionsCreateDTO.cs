using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BookDTO
{
    public class BorrowerTransactionsCreateDTO
    {
       // public string? BorrowerName { get; set; } 
        public int BookId { get; set; }
        [NolongpastDate(2000)]
        public DateTime BorrowDate { get; set; }
        [NolongpastDate(2000)]
        [NoLongFutureDateAttribute(10)]
        public DateTime DueDate { get; set; }
        [NolongpastDate(2000)]
        [NoLongFutureDateAttribute(10)]
        public DateTime OverDueDate { get; set; }
        [NolongpastDate(2000)]
        [NoLongFutureDateAttribute(10)]
        public DateTime? ReturnDate { get; set; }
        public decimal FineAmount { get; set; }
        public string? TeacherId { get; set; }
         public int? StaffId { get; set; }
        public int? StudentId { get; set; }
       
    }
    public class updateBorrowerTransactionsCreateDTO
    {
        // public string? BorrowerName { get; set; } 
        public int BookId { get; set; }
        [NolongpastDate(2000)]
        public DateTime BorrowDate { get; set; }
        [NolongpastDate(2000)]
        [NoLongFutureDateAttribute(10)]
        public DateTime DueDate { get; set; }
        //[NolongpastDate(2000)]
        //[NoLongFutureDateAttribute(10)]
        //public DateTime OverDueDate { get; set; }
        //[NolongpastDate(2000)]
        //[NoLongFutureDateAttribute(10)]
        //public DateTime? ReturnDate { get; set; }
        public decimal FineAmount { get; set; }
        public string? TeacherId { get; set; }
        public int? StaffId { get; set; }
        public int? StudentId { get; set; }

    }
}
