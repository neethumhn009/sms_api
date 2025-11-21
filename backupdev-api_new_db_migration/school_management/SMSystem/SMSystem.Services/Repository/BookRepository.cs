using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BookDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.LibraryManagement;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class BookRepository : IBook
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;
        public BookRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }



        public async Task<List<BookGetDTO>> GetAllBooksAsync(int schoolId)
        {
            var book = await _context.Books
           .Include(h => h.School).Where(b=>b.SchoolId==schoolId)

          .Select(book => new BookGetDTO
          {
              Id = book.Id,
              Title = book.Title,
              Author = book.Author,
              ISBN = book.ISBN,
              BookPrice = book.BookPrice,
              Genre = book.Genre,
              Year = book.Year,
              AvailableCount = book.AvailableCount,
              TotalCount = book.TotalCount,
              Status = book.Status,
              SchoolId = book.SchoolId

          }).ToListAsync();
            return book; ;
        }

        public async Task<BookGetDTO> GetBookByIdAsync(int bookId, int schoolId)
        {
            var book = await _context.Books
                .AsNoTracking()
                .Where(e => e.Id == bookId && e.SchoolId == schoolId)
                .Select(e => new BookGetDTO
                {
                    Id = e.Id,
                    Title = e.Title,
                    Author = e.Author,
                    ISBN = e.ISBN,
                    BookPrice = e.BookPrice,
                    Genre = e.Genre,
                    Year = e.Year,
                    AvailableCount = e.AvailableCount,
                    TotalCount = e.TotalCount,
                    Status = e.Status,
                    SchoolId = e.SchoolId
                })
                .FirstOrDefaultAsync();

            return book;
        }

        public async Task<BookGetDTO> CreateBookAsync(BookCreateDTO bookDto)
        {
            if (bookDto == null)
            {
                throw new ArgumentNullException(nameof(bookDto), "Book data cannot be null.");
            }
            // Validate AvailableCount and TotalCount
            if (bookDto.AvailableCount > bookDto.TotalCount)
            {
                throw new KeyNotFoundException("Available count cannot exceed total count.");
            }
            var academicYearExists = await _context.AcademicYear.AnyAsync(a => a.AcademicYearId == bookDto.AcademicYearId);
            if (!academicYearExists)
            {
                throw new KeyNotFoundException("AcademicYearId not found.");
            }


            // Map BookCreateDTO to the Book entity
            var book = new Book
            {
                Title = bookDto.Title,
                Author = bookDto.Author,
                ISBN = bookDto.ISBN,
                BookPrice = bookDto.BookPrice,
                Genre = bookDto.Genre,
                Year = bookDto.Year,
                AvailableCount = bookDto.AvailableCount,
                TotalCount = bookDto.TotalCount,
                // Set status based on AvailableCount
                Status = bookDto.AvailableCount > 0,
                SchoolId = bookDto.SchoolId,
                AcademicYearId = bookDto.AcademicYearId  
            };

            await _context.Books.AddAsync(book);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("An error occurred while saving the book to the database.", ex);
            }

            var bookGetDto = new BookGetDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                BookPrice = book.BookPrice,
                Genre = book.Genre,
                Year = book.Year,
                AvailableCount = book.AvailableCount,
                TotalCount = book.TotalCount,
                Status = book.Status,
                SchoolId = book.SchoolId,
                AcademicYearId = bookDto.AcademicYearId  

            };

            return bookGetDto;
        }

        public async Task<bool> UpdateBookAsync(int id, BookCreateDTO bookDto)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return false;

            book.Title = bookDto.Title;
            book.Author = bookDto.Author;
            book.ISBN = bookDto.ISBN;
            book.BookPrice = bookDto.BookPrice;
            book.Genre = bookDto.Genre;
            book.TotalCount = bookDto.TotalCount;
            book.AvailableCount = bookDto.AvailableCount;

            // Set status based on AvailableCount
            book.Status = bookDto.AvailableCount > 0;

            book.Year = bookDto.Year;
            book.SchoolId = bookDto.SchoolId;
            book.AcademicYearId = bookDto.AcademicYearId;

            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<bool> DeleteBookAsync(int id)
        {
            // Attempt to find the book by its ID
            var book = await _context.Books
                .Include(b => b.BorrowerTransactions) // Include related transactions
                .FirstOrDefaultAsync(b => b.Id == id);

            // Check if the book was found
            if (book == null)
            {
                throw new KeyNotFoundException($"Book with ID {id} not found.");
            }

           
            if (book.BorrowerTransactions.Any(bt => bt.ReturnDate == null))
            {
                throw new InvalidOperationException($"Book {book.Id} has active transactions and cannot be deleted.");
            }

          
            _context.Books.Remove(book);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
               
                throw new Exception($"An error occurred while trying to delete the book: {ex.Message}", ex);
            }

            // Successfully deleted the book
            return true;
        }

        public async Task<List<BorrowerTransactionsGetDTO>> GetAllBorrowContactsAsync(int schoolId,int academicyearId)
        {
            var borrowerTransactions = await _context.BorrowerTransactions
                .Include(h => h.Teacher)
                .Include(h => h.Student)
                .Include(h => h.Staff)
                .Include(h => h.Books)
                .Where(b => b.ReturnDate == null&&b.schoolId==schoolId&&b.academicyearId==academicyearId)
                .ToListAsync();

            return borrowerTransactions
                .Select(bt =>
                {
                    var dto = bt.ToGetBorrowerTransactions();
                    dto.FineAmount = CalculateFine(bt.DueDate); // add your fine logic
                    return dto;
                })
                .ToList();
        }



        public async Task<BorrowerTransactionsGetDTO> GetTransactionByIdAsync(int id)
        {
            var transactionDto = await _context.BorrowerTransactions
                .AsNoTracking() // Add AsNoTracking for improved performance
                .Include(t => t.Books) // Assuming Books is the navigation property to a Book entity
                .Where(t => t.TransactionId == id)
                .Select(t => new BorrowerTransactionsGetDTO
                {
                    TransactionId = t.TransactionId,
                    BorrowerName = t.BorrowerName,
                    BookId = t.BookId,
                    BookName = t.Books.Title,
                    ISBN=t.Books.ISBN,
                    Author =t.Books.Author,
                    BorrowDate = t.BorrowDate,
                    DueDate = t.DueDate,
                    OverDueDate = t.OverDueDate,
                    ReturnDate = t.ReturnDate,
                    FineAmount = CalculateFine(t.DueDate),
                    StudentId = t.StudentId ?? 0,
                    TeacherId = t.TeacherId ?? null,
                    StaffId = t.StaffId
                })
                .FirstOrDefaultAsync();

            return transactionDto; // Returns null if no transaction is found
        }


        public async Task<BorrowerTransactionsGetDTO> CreateTransactionAsync(TransactionContactCreateDTO transactionDTO)
        {
            var academicyear = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == transactionDTO.academicyearId);
            if (academicyear == null)
            {
                throw new InvalidOperationException("academicyearId not found");
            }
            var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == transactionDTO.schoolId);
            if (school == null)
            {
                throw new InvalidOperationException("schoolId not found");
            }
             var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == transactionDTO.BookId);
            if (book == null)
            {
                throw new InvalidOperationException("Book not found.");
            }
            if (book?.AvailableCount <= 0)
    {
        throw new InvalidOperationException("Book is not available for borrowing.");
    }

    // Validate userId
    bool isTeacherIdValid = !string.IsNullOrEmpty(transactionDTO.UserId?.TeacherId) &&
                              await _context.Users.AnyAsync(u => u.Id == transactionDTO.UserId.TeacherId);

    bool isStudentIdValid = transactionDTO.UserId?.StudentId > 0 &&
                              await _context.Students.AnyAsync(s => s.StudentId == transactionDTO.UserId.StudentId);

    bool isStaffIdValid = !string.IsNullOrEmpty(transactionDTO.UserId?.StaffId.ToString()) &&
                           await _context.Staffs.AnyAsync(u => u.Id == transactionDTO.UserId.StaffId);

    int validIdCount = (isTeacherIdValid ? 1 : 0) + (isStudentIdValid ? 1 : 0) + (isStaffIdValid ? 1 : 0);
    if (validIdCount != 1)
    {
        throw new InvalidOperationException("Exactly one of the Teacher ID, Student ID, or Staff ID must be valid.");
    }

    // Determine userId to check transactions
    string? userId = isTeacherIdValid ? transactionDTO.UserId.TeacherId :
                      isStudentIdValid ? transactionDTO.UserId.StudentId.ToString() :
                      transactionDTO.UserId.StaffId.ToString();

    // Check for active transactions
    var activeTransactionCount = await _context.BorrowerTransactions
        .CountAsync(t => (t.TeacherId == userId || t.StudentId.ToString() == userId || t.StaffId.ToString() == userId) && t.ReturnDate == null);

    if (activeTransactionCount > 4)
    {
        throw new InvalidOperationException("User cannot have multiple active transactions. Please return the book first.");
    }

    // Calculate OverDueDate based on provided DueDate
    int gracePeriodDays = 7; // Configurable grace period
    var overDueDate = transactionDTO.DueDate.AddDays(gracePeriodDays);

    var transaction = new BorrowerTransactions
    {
        BookId = transactionDTO.BookId,
        BorrowDate = DateTime.Now,
        DueDate = transactionDTO.DueDate,  // Use the DueDate from request
        OverDueDate = overDueDate,         // Calculated OverDueDate
        FineAmount = 0,
        schoolId=transactionDTO.schoolId,
        academicyearId=transactionDTO.academicyearId
    };

    // Set BorrowerName
    if (isTeacherIdValid)
    {
        transaction.TeacherId = transactionDTO.UserId?.TeacherId;
        var teacher = await _context.Users.FindAsync(transaction.TeacherId);
        transaction.BorrowerName = teacher != null ? $"{teacher.FirstName} {teacher.MiddleName} {teacher.LastName}".Trim() : null;
    }
    else if (isStudentIdValid)
    {
        transaction.StudentId = transactionDTO.UserId?.StudentId;
        var student = await _context.Students.FindAsync(transaction.StudentId);
        transaction.BorrowerName = student != null ? $"{student.FirstName} {student.MiddelName} {student.LastName}".Trim() : null;
    }
    else if (isStaffIdValid)
    {
        transaction.StaffId = (int)(transactionDTO.UserId?.StaffId);
        var staff = await _context.Staffs.FindAsync(transaction.StaffId);
        transaction.BorrowerName = staff != null ? $"{staff.FirstName} {staff.MiddleName} {staff.LastName}".Trim() : null;
    }

    // Handle missing BorrowerName
    if (string.IsNullOrEmpty(transaction.BorrowerName))
    {
        throw new InvalidOperationException("Borrower name could not be determined.");
    }

    // Save the transaction
    using (var transactionScope = await _context.Database.BeginTransactionAsync())
    {
        try
        {
            book.AvailableCount--;
            _context.Books.Update(book);
            await _context.BorrowerTransactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
            await transactionScope.CommitAsync();
        }
        catch (DbUpdateException ex)
        {
            await transactionScope.RollbackAsync();
            throw new DbUpdateConcurrencyException("An error occurred while saving the transaction to the database.", ex);
        }
    }

    return new BorrowerTransactionsGetDTO
    {
        TransactionId = transaction.TransactionId,
        BookId = transaction.BookId,
        BookName = book?.Title,
        BorrowerName = transaction.BorrowerName,
        BorrowDate = transaction.BorrowDate,
        DueDate = transaction.DueDate,   // Use the passed DueDate
        OverDueDate = transaction.OverDueDate,  // Calculated OverDueDate
        ReturnDate = transaction.ReturnDate,
        TeacherId = transaction.TeacherId,
        StudentId = transaction.StudentId,
        StaffId = transaction.StaffId,
        schoolId=transaction.schoolId,
        academicyearId=transaction.academicyearId
    };
        }


        public async Task<BorrowerTransactionsGetDTO> UpdateTransactionAsync(int transactionId, updateBorrowerTransactionsCreateDTO transactionDTO)
        {
            var transaction = await _context.BorrowerTransactions
                .Include(bt => bt.Books)
                .Include(bt => bt.Student)
                .Include(bt => bt.Staff)
                .Include(bt => bt.Teacher)
                .FirstOrDefaultAsync(bt => bt.TransactionId == transactionId);

            if (transaction == null)
            {
                throw new InvalidOperationException("Transaction not found.");
            }
            // Check if the fine has already been calculated for this transaction
            if (transaction.FineAmount > 0)
            {
                throw new InvalidOperationException("The fine has already been calculated for this transaction.");
            }


            // Validate teacher, student, and staff existence
            bool teacherExists = string.IsNullOrEmpty(transactionDTO.TeacherId) ||
                                 await _context.Users.AnyAsync(u => u.Id == transactionDTO.TeacherId);

            bool studentExists = transactionDTO.StudentId.HasValue && await _context.Students.AnyAsync(u => u.StudentId == transactionDTO.StudentId.Value);

            var staffExists = !string.IsNullOrEmpty(transactionDTO.StaffId.ToString()) && await _context.Staffs.AnyAsync(u => u.Id.ToString() == transactionDTO.StaffId.ToString());

            if (!teacherExists && !studentExists && !staffExists)
            {
                throw new InvalidOperationException("At least one of the Teacher ID, Student ID, or Staff ID must be valid.");
            }
            // Validate the dates' logical sequence
            if (transactionDTO.BorrowDate.Date >= transactionDTO.DueDate.Date)
            {
                throw new InvalidOperationException("Borrow Date cannot be later than Due Date.");
            }

            //if (transactionDTO.DueDate.Date >= transactionDTO.OverDueDate.Date)
            //{
            //    throw new InvalidOperationException("Due Date must be earlier than Overdue Date.");
            //}
          
            //if (transactionDTO.ReturnDate.HasValue)
            //{
            //    if (transactionDTO.ReturnDate.Value < transactionDTO.BorrowDate)
            //    {
            //        throw new InvalidOperationException("Return Date cannot be earlier than Borrow Date.");
            //    }

            //    if (transactionDTO.ReturnDate.Value > transactionDTO.DueDate)
            //    {
            //        throw new InvalidOperationException("Return Date cannot be later than Due Date.");
            //    }
            //}
                // Set BorrowerName based on the existing valid IDs
                if (studentExists)
            {
                var student = await _context.Students.FindAsync(transactionDTO.StudentId);
                if (student != null)
                {
                    transaction.BorrowerName = CombineNames(student.FirstName, student.MiddelName, student.LastName);
                }
            }
            else if (teacherExists)
            {
                var teacher = await _context.Users.FindAsync(transactionDTO.TeacherId);
                if (teacher != null)
                {
                    transaction.BorrowerName = CombineNames(teacher.FirstName, teacher.MiddleName, teacher.LastName);
                }
            }
            else if (staffExists)
            {
                var staff = await _context.Staffs.FirstOrDefaultAsync(u => u.Id.ToString() == transactionDTO.StaffId.ToString());
                if (staff != null)
                {
                    transaction.BorrowerName = CombineNames(staff.FirstName, staff.MiddleName, staff.LastName);
                }
            }

            // Update transaction properties
            transaction.BookId = transactionDTO.BookId;
            transaction.FineAmount = transactionDTO.FineAmount;

            transaction.BorrowDate = transactionDTO.BorrowDate != default ? transactionDTO.BorrowDate : transaction.BorrowDate;
            transaction.DueDate = transactionDTO.DueDate != default ? transactionDTO.DueDate : transaction.DueDate;
            //transaction.OverDueDate = transactionDTO.OverDueDate != default ? transactionDTO.OverDueDate : transaction.OverDueDate;
            //transaction.ReturnDate = transactionDTO.ReturnDate != default ? transactionDTO.ReturnDate : transaction.ReturnDate;

            transaction.TeacherId = teacherExists ? transactionDTO.TeacherId : transaction.TeacherId;
            transaction.StudentId = studentExists ? transactionDTO.StudentId : transaction.StudentId;
            transaction.StaffId = staffExists ? transactionDTO.StaffId : transaction.StaffId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("An error occurred while updating the transaction in the database.", ex);
            }

            return new BorrowerTransactionsGetDTO
            {
                TransactionId = transaction.TransactionId,
                BookId = transaction.BookId,
                BookName = transaction.Books?.Title, // Safely access Title
                BorrowerName = transaction.BorrowerName,
                BorrowDate = transaction.BorrowDate,
                DueDate = transaction.DueDate,
                OverDueDate=transaction.OverDueDate,
                ReturnDate=transaction.ReturnDate,
                TeacherId = transaction.TeacherId,
                StudentId = transaction.StudentId,
                StaffId = transaction.StaffId // Safely set StaffId
            };
        }

        // Helper method to combine names
        private string CombineNames(string firstName, string middleName, string lastName)
        {
            return $"{firstName} {(string.IsNullOrWhiteSpace(middleName) ? "" : $"{middleName} ")}{lastName}".Trim();
        }

        public async Task<(bool result, decimal fine, string borrowerName, string bookName)> ReturnBookAsync(int transactionId)
        {
            var transaction = await _context.BorrowerTransactions
                                            .Include(t => t.Books)
                                            .FirstOrDefaultAsync(t => t.TransactionId == transactionId && t.ReturnDate == null);

            if (transaction == null)
            {
                return (false, 0m, null, null);
            }

            // Set the return date and calculate fine
            transaction.ReturnDate = DateTime.Now;
            transaction.FineAmount = CalculateFine(transaction.DueDate);
            decimal fine = transaction.FineAmount;
            transaction.Books.AvailableCount += 1;

            // Check if the borrower has other active transactions
            bool hasOtherTransactions = await _context.BorrowerTransactions
                                                      .AnyAsync(t => (t.StudentId == transaction.StudentId ||
                                                                      t.TeacherId == transaction.TeacherId ||
                                                                      t.StaffId == transaction.StaffId) &&
                                                                      t.TransactionId != transactionId &&
                                                                      t.ReturnDate == null);

            if (!hasOtherTransactions)
            {
                _context.BorrowerTransactions.Remove(transaction);
            }

            await _context.SaveChangesAsync();

            // Retrieve borrower name and book name
            var borrowerName = transaction.BorrowerName;
            var bookName = transaction.Books.Title;

            return (true, fine, borrowerName, bookName);
        }
        public async Task<bool> DeleteTransactionAsync(int transactionId)
        {
            var transaction = await _context.BorrowerTransactions.FindAsync(transactionId);
            if (transaction == null)
            {
                return false;
            }

            if (transaction.ReturnDate == null)
            {
                return false;
            }

            _context.BorrowerTransactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return true;
        }

        //************************************TEACHER SIDE********************************************//

        public async Task<List<TeachersBooksDTO>> GetAllBooksByTeacherIdAsync(string teacherId)
        {
            var teacher = await _userManager.FindByIdAsync(teacherId);
            if (teacher == null)
            {
                return new List<TeachersBooksDTO>(); // Or throw an exception
            }

            var books = await _context.Books
                .Include(h => h.School)
                .ToListAsync();

            // Use the BookMapper to map to TeachersBooksDTO
            return books.Select(book => book.ToGetBookByTeacher()).ToList();
        }

        public async Task<List<TeachersBorrowersDTO>> GetTeachersBorrowContactsByTeacherAsync(string teacherId)
        {
            // Retrieve BorrowerTransactions filtered by the provided teacherId
            var borrowerTransactions = await _context.BorrowerTransactions
                .Include(b => b.Books) // Include book titles
                .Where(b => b.TeacherId == teacherId) // Filter by teacherId
                .ToListAsync();

            // Map the retrieved borrower transactions to the StudentsBorrowersDTO using the mapper
            var teachersBorrowersDTOs = borrowerTransactions
                .Select(t => t.ToGetTeacherBorrower())
                .ToList();

            // Calculate fines for each transaction
            foreach (var dto in teachersBorrowersDTOs)
            {
                dto.FineAmount = CalculateFine(dto.DueDate);
            }

            return teachersBorrowersDTOs;
        }


        public async Task<List<TeachersBorrowersDTO>> GetTeacherFineAsync(string teacherId)
        {
            // Retrieve BorrowerTransactions filtered by the provided teacherId and check for overdue
            var borrowerTransactions = await _context.BorrowerTransactions
                .Include(b => b.Books)
                .Where(b => b.TeacherId == teacherId &&
                             b.DueDate < DateTime.Now)
                .ToListAsync();

            // Calculate fines for overdue transactions after retrieval
            var result = borrowerTransactions
                .Select(borrowerTransaction => new TeachersBorrowersDTO
                {
                    TransactionId = borrowerTransaction.TransactionId,
                    TeacherId = borrowerTransaction.TeacherId,
                    BorrowerName = borrowerTransaction.BorrowerName,
                    BookId = borrowerTransaction.BookId,
                    BookName = borrowerTransaction.BookName,
                    BorrowDate = borrowerTransaction.BorrowDate,
                    DueDate = borrowerTransaction.DueDate,
                    OverDueDate = borrowerTransaction.OverDueDate,
                    FineAmount = CalculateFine(borrowerTransaction.DueDate)
                })
                .Where(dto => dto.FineAmount > 0)
                .ToList();

            // Return the list of overdue fines
            return result;
        }


        public async Task<List<StudentsBorrowersDTO>> GetAllStudentsBorrowContactsAsync(string assignTeacherId)
        {
            // Validate if the teacherId exists in the TeacherClass table
            var teacherClass = await _context.TeacherClasses
                .FirstOrDefaultAsync(tc => tc.TeacherId == assignTeacherId);

            if (teacherClass == null)
            {
                return new List<StudentsBorrowersDTO>(); // Return an empty list if no assignments found
            }

            int classId = teacherClass.ClassId; // Extract ClassId
            int divisionId = teacherClass.DivisionId; // Extract DivisionId

            // Retrieve the list of studentIds for the specified assign teacher's class and division
            var studentIds = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId)
                .Select(s => s.StudentId)
                .ToListAsync();

            // If there are no studentIds, return an empty list
            if (!studentIds.Any())
            {
                return new List<StudentsBorrowersDTO>();
            }

            // Retrieve BorrowerTransactions filtered by the retrieved studentIds
            var borrowerTransactions = await _context.BorrowerTransactions
                .Include(b => b.Books) // Include book titles
                .Where(b => b.StudentId.HasValue && studentIds.Contains(b.StudentId.Value))
                .ToListAsync();

            // Map the retrieved borrower transactions to the StudentsBorrowersDTO using the mapper
            var studentsBorrowersDTOs = borrowerTransactions
                .Select(t => t.ToGetStudentBorrower())
                .ToList();

            // Calculate fines for each transaction
            foreach (var dto in studentsBorrowersDTOs)
            {
                dto.FineAmount = CalculateFine(dto.DueDate);
            }

            return studentsBorrowersDTOs;
        }

        public async Task<List<StudentsBorrowersDTO>> GetAllStudentsFineAsync(string teacherId)
        {
            // Validate the teacherId in the TeacherClass table and retrieve the ClassId and DivisionId
            var teacherClass = await _context.TeacherClasses
                .Where(tc => tc.TeacherId == teacherId)
                .Select(tc => new { tc.ClassId, tc.DivisionId })
                .FirstOrDefaultAsync();

            if (teacherClass == null)
            {
                return new List<StudentsBorrowersDTO>(); // Early return if no valid assignment is found
            }

            // Retrieve the list of studentIds for the specified class and division
            var studentIds = await _context.Students
                .Where(s => s.ClassId == teacherClass.ClassId && s.DivisionId == teacherClass.DivisionId)
                .Select(s => s.StudentId)
                .ToListAsync();

            // Ensure studentIds is not null or empty to avoid unnecessary queries
            if (!studentIds.Any())
            {
                return new List<StudentsBorrowersDTO>();
            }

            // Retrieve BorrowerTransactions filtered by the studentIds and check for overdue
            var borrowerTransactions = await _context.BorrowerTransactions
                .Include(b => b.Books) // Include Books if you want to access book titles
                .Where(b => b.StudentId.HasValue &&
                             studentIds.Contains(b.StudentId.Value) &&
                             b.DueDate < DateTime.Now) // Filter: only those with overdue books
                .ToListAsync();

            // Calculate fines for overdue transactions after retrieval
            var result = borrowerTransactions
                .Select(borrowerTransaction => new StudentsBorrowersDTO
                {
                    TransactionId = borrowerTransaction.TransactionId,
                    StudentId = borrowerTransaction.StudentId.Value, // Student ID
                    BorrowerName = borrowerTransaction.BorrowerName,
                    BookId = borrowerTransaction.Books?.Id ?? 0, // Map Book ID, handle null
                    BookName = borrowerTransaction.Books?.Title, // Map Book Name, handle null
                    BorrowDate = borrowerTransaction.BorrowDate, // Map Borrow Date
                    DueDate = borrowerTransaction.DueDate, // Map Due Date
                    OverDueDate = borrowerTransaction.DueDate,// Student Name
                    FineAmount = CalculateFine(borrowerTransaction.DueDate) // Calculate fine for overdue transactions
                })
                .Where(dto => dto.FineAmount > 0) // Only include those with a fine greater than 0
                .ToList();

            return result ?? new List<StudentsBorrowersDTO>();
        }

        //*************************************STUDENT SIDE********************************************//


        public async Task<List<BookGetDTO>> GetAllBooksByStudentIdAsync(int studentId)
        {
            // Validate the studentId against the Student table
            var student = await _context.Students.FindAsync(studentId);
            if (student == null)
            {
                // Return an empty list or throw an exception for invalid studentId
                return new List<BookGetDTO>(); // Or: throw new ArgumentException("Invalid Student ID");
            }

            // If the studentId is valid, proceed to fetch the list of books
            var books = await _context.Books
                .Include(b => b.School) // Including related School data
                .ToListAsync();

            // Use the BookMapper to map each book to a TeachersBooksDTO
            return books.Select(book => book.ToGetBook()).ToList();
        }

        public async Task<List<StudentsBorrowersDTO>> GetStudentsBorrowContactsAsync(int studentId)
        {
            // Retrieve BorrowerTransactions filtered by the provided studentId
            var borrowerTransactions = await _context.BorrowerTransactions
                .Include(b => b.Books) // Include book titles
                .Where(b => b.StudentId == studentId) // Filter by studentId
                .ToListAsync();

            // Map the retrieved borrower transactions to the StudentsBorrowersDTO using the mapper
            var studentsBorrowersDTOs = borrowerTransactions
                .Select(t => t.ToGetStudentBorrower())
                .ToList();

            // Calculate fines for each transaction
            foreach (var dto in studentsBorrowersDTOs)
            {
                dto.FineAmount = CalculateFine(dto.DueDate);
            }

            return studentsBorrowersDTOs;
        }

        public async Task<List<StudentsBorrowersDTO>> GetStudentFineAsync(int studentId)
        {
            // Retrieve BorrowerTransactions filtered by the provided studentId and check for overdue
            var borrowerTransactions = await _context.BorrowerTransactions
                .Include(b => b.Books) // Optionally include Books if you want to access the title
                .Where(b => b.StudentId == studentId &&
                             b.DueDate < DateTime.Now) // Filter: only those with overdue books
                .ToListAsync();

            // Calculate fines for overdue transactions after retrieval
            var result = borrowerTransactions
                .Select(borrowerTransaction => new StudentsBorrowersDTO
                {
                    TransactionId = borrowerTransaction.TransactionId,
                    StudentId = borrowerTransaction.StudentId.Value, // ensure StudentId is not null
                    BorrowerName = borrowerTransaction.BorrowerName,  // assuming BorrowerName is available
                    BookId = borrowerTransaction.BookId,
                    BookName = borrowerTransaction.BookName,
                    BorrowDate = borrowerTransaction.BorrowDate,
                    DueDate = borrowerTransaction.DueDate,
                    OverDueDate = borrowerTransaction.OverDueDate,
                    FineAmount = CalculateFine(borrowerTransaction.DueDate) // Calculate fines for overdue transactions
                })
                .Where(dto => (int)dto.FineAmount > 0) // Only include those with a fine greater than 0
                .ToList();

            // Return the list of student fines
            return result; // This will now be a list of StudentsBorrowersDTO
        }

        // Private Class
        // Make the method static
        private static decimal CalculateFine(DateTime dueDate)
        {
            if (dueDate == default) return 0;

            DateTime today = DateTime.Now.Date;
            int overdueDays = (today.Date - dueDate.Date).Days;

            if (overdueDays <= 0) return 0;
            decimal fineAmount;

            if (overdueDays <= 10)
            {
                fineAmount = 10.00m;
            }
            else
            {
                fineAmount = 10.00m + (overdueDays - 10) * 1.00m;
            }

            return fineAmount;
        }
        public async Task<int> GetbookdetailAsync(int schoolId)
        {
            return await _context.Books.Where(s => s.SchoolId == schoolId).SumAsync(b => b.TotalCount); ;
        }
        public async Task<(int borrowedCount, int overdueCount)> GetBorrowedAndOverdueCountsAsync(int schoolId, int academicYearId)
        {
            // Separate query 1 – total borrowed books
            var borrowedCount = await _context.BorrowerTransactions
                .Where(bt => bt.schoolId == schoolId && bt.academicyearId == academicYearId && bt.ReturnDate == null)
                .CountAsync();

            // Separate query 2 – overdue books (not returned & due date < today)
            var overdueCount = await _context.BorrowerTransactions
                .Where(bt => bt.schoolId == schoolId &&
                             bt.academicyearId == academicYearId &&
                             bt.ReturnDate == null &&
                             bt.DueDate < DateTime.Today)
                .CountAsync();

            return (borrowedCount, overdueCount);
        }

    }


}
