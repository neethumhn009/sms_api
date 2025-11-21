using SMSystem.Entity.ModelDTO.BookDTO;
using SMSystem.Entity.Models.LibraryManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IBook
    {
        Task<List<BookGetDTO>> GetAllBooksAsync(int schoolId);
        Task<BookGetDTO> GetBookByIdAsync(int bookId, int schoolId);
        Task<BookGetDTO> CreateBookAsync(BookCreateDTO bookDto);
        Task<bool> UpdateBookAsync(int id, BookCreateDTO bookDto);
        Task<bool> DeleteBookAsync(int Id);
        Task<List<BorrowerTransactionsGetDTO>> GetAllBorrowContactsAsync(int schoolId,int academicyearId);
        Task<BorrowerTransactionsGetDTO> GetTransactionByIdAsync(int id);
        Task<BorrowerTransactionsGetDTO> CreateTransactionAsync(TransactionContactCreateDTO transactionDTO);
        Task<BorrowerTransactionsGetDTO> UpdateTransactionAsync(int transactionId, updateBorrowerTransactionsCreateDTO transactionDTO);
        Task<(bool result, decimal fine, string borrowerName, string bookName)> ReturnBookAsync(int transactionId);
     Task<bool> DeleteTransactionAsync(int transactionId);

        //****************TEACHER SIDE***********************//
        Task<List<TeachersBooksDTO>> GetAllBooksByTeacherIdAsync(string teacherId);
        Task<List<TeachersBorrowersDTO>> GetTeachersBorrowContactsByTeacherAsync(string teacherId);
        Task<List<TeachersBorrowersDTO>> GetTeacherFineAsync(string teacherId);
        Task<List<StudentsBorrowersDTO>> GetAllStudentsBorrowContactsAsync(string assignTeacherId);
        Task<List<StudentsBorrowersDTO>> GetAllStudentsFineAsync(string assignTeacherId);

        //******************STUDENT/PARENT SIDE**********************************//
        Task<List<BookGetDTO>> GetAllBooksByStudentIdAsync(int studentId);
        Task<List<StudentsBorrowersDTO>> GetStudentsBorrowContactsAsync(int studentId);
        Task<List<StudentsBorrowersDTO>> GetStudentFineAsync(int studentId);
        Task<int>GetbookdetailAsync(int schoolId);
        Task<(int borrowedCount, int overdueCount)> GetBorrowedAndOverdueCountsAsync(int schoolId, int academicYearId);



    }

}
