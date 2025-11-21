using Microsoft.AspNetCore.Components.Forms;
using SMSystem.Entity.ModelDTO.BookDTO;
using SMSystem.Entity.ModelDTO.Homwork;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.LibraryManagement;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class BookMapper
    {
        public static BookGetDTO ToGetBook(this Book book)
        {
            return new BookGetDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                BookPrice = book.BookPrice,
                Genre = book.Genre,
                TotalCount = book.TotalCount,
                AvailableCount = book.AvailableCount,
                Status = book.Status,
                Year = book.Year,
                SchoolId = book.SchoolId,
                AcademicYearId = book.AcademicYearId,


            };
        }

        public static Book ToCreateBook(this BookCreateDTO bookDTO)
        {
            return new Book
            {
                Title = bookDTO.Title,
                Author = bookDTO.Author,
                ISBN = bookDTO.ISBN,
                BookPrice = bookDTO.BookPrice,
                Genre = bookDTO.Genre,
                TotalCount = bookDTO.TotalCount,
                AvailableCount = bookDTO.AvailableCount,
                Year = bookDTO.Year,
                SchoolId = bookDTO.SchoolId,
                AcademicYearId = bookDTO.AcademicYearId,

            };
        }

        public static TeachersBooksDTO ToGetBookByTeacher(this Book book)
        {
            return new TeachersBooksDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Edition = book.Year,
                Genre = book.Genre,
                BookPrice = book.BookPrice,
                Status = book.Status,
                 

            };
        }

        public static BorrowerTransactionsGetDTO ToGetBorrowerTransactions(this BorrowerTransactions borrowerTransactions)
        {
            var borrowerName = GetBorrowerName(borrowerTransactions);
            Console.WriteLine($"[DEBUG] Borrower name: '{borrowerName}'"); // Add logging here

            return new BorrowerTransactionsGetDTO
            {
                TransactionId = borrowerTransactions.TransactionId,
                BorrowerName = borrowerName,
                BookId = borrowerTransactions.BookId,
                BookName = borrowerTransactions.Books?.Title ?? "Unknown Book",
                BorrowDate = borrowerTransactions.BorrowDate,
                DueDate = borrowerTransactions.DueDate,
                OverDueDate = borrowerTransactions.OverDueDate,
                ReturnDate = borrowerTransactions.ReturnDate,
                FineAmount = borrowerTransactions.FineAmount,
                TeacherId = borrowerTransactions.TeacherId,
                StudentId = borrowerTransactions.StudentId,
                StaffId = borrowerTransactions.StaffId,
                Author=borrowerTransactions.Books?.Author,
            };
        }


        private static string GetBorrowerName(BorrowerTransactions borrowerTransactions)
        {
            if (borrowerTransactions.Teacher != null)
                return CombineName(borrowerTransactions.Teacher.FirstName, borrowerTransactions.Teacher.MiddleName, borrowerTransactions.Teacher.LastName);

            if (borrowerTransactions.Student != null)
                return CombineName(borrowerTransactions.Student.FirstName, borrowerTransactions.Student.MiddelName, borrowerTransactions.Student.LastName);

            if (borrowerTransactions.Staff != null)
                return CombineName(borrowerTransactions.Staff.FirstName, borrowerTransactions.Staff.MiddleName, borrowerTransactions.Staff.LastName);

            return null;
        }


        private static string CombineName(string firstName, string middleName, string lastName)
        {
            var parts = new List<string>
    {
        firstName?.Trim(),
        middleName?.Trim(),
        lastName?.Trim()
    };

            return string.Join(" ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
        }



        public static BorrowerTransactions ToCreateBookTransactions(this BorrowerTransactionsCreateDTO borrowerTransactionsDTO)
        {
            return new BorrowerTransactions
            {
               // BorrowerName = borrowerTransactionsDTO.BorrowerName,
                BookId = borrowerTransactionsDTO.BookId,
                BorrowDate = borrowerTransactionsDTO.BorrowDate,
                DueDate = borrowerTransactionsDTO.DueDate,
                OverDueDate = borrowerTransactionsDTO.OverDueDate,
                ReturnDate = borrowerTransactionsDTO.ReturnDate,
                FineAmount = borrowerTransactionsDTO.FineAmount,
                TeacherId=borrowerTransactionsDTO.TeacherId,
                StudentId=borrowerTransactionsDTO.StudentId,
               // StaffId=borrowerTransactionsDTO.StaffId,

            };
        }

        public static StudentsBorrowersDTO ToGetStudentBorrower(this BorrowerTransactions borrowerTransactions)
        {
            return new StudentsBorrowersDTO
            {
              
                   TransactionId = borrowerTransactions.TransactionId,
                   BorrowerName = borrowerTransactions.BorrowerName,
                   BookId = borrowerTransactions.BookId,
                   BookName = borrowerTransactions.Books?.Title ?? "Unknown Book",
                   BorrowDate = borrowerTransactions.BorrowDate,
                   DueDate = borrowerTransactions.DueDate,
                   OverDueDate = borrowerTransactions.OverDueDate,
                   FineAmount = 0, // Initialized to 0, will be set later in the repository/service method
                   StudentId = borrowerTransactions.StudentId,
               };
      
        }

        public static TeachersBorrowersDTO ToGetTeacherBorrower(this BorrowerTransactions borrowerTransactions)
        {
            return new TeachersBorrowersDTO
            {

                TransactionId = borrowerTransactions.TransactionId,
                BorrowerName = borrowerTransactions.BorrowerName,
                BookId = borrowerTransactions.BookId,
                BookName = borrowerTransactions.Books?.Title ?? "Unknown Book",
                BorrowDate = borrowerTransactions.BorrowDate,
                DueDate = borrowerTransactions.DueDate,
                OverDueDate = borrowerTransactions.OverDueDate,
                FineAmount = 0, // Initialized to 0, will be set later in the repository/service method
               TeacherId = borrowerTransactions.TeacherId,
            };

        }



    }

    }
    

