using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SMSystem.Entity.ModelDTO.BookDTO;
using SMSystem.Entity.ModelDTO.IncomeDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.LibraryManagement;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly IBook _repository;

        public LibraryController(IBook repository)
        {
            this._repository = repository;
        }
        [HttpGet("GetAllBooks/{schoolId:int}")]
        public async Task<IActionResult> GetAllBooks(int schoolId)
        {
            var books = await _repository.GetAllBooksAsync(schoolId);
            return Ok(books);
        }

        [HttpGet("GetBookById/{BookId:int}/{SchoolId:int}")]
        public async Task<IActionResult> GetBookById([FromRoute] int BookId, [FromRoute] int SchoolId) // Specify type for SchoolId
        {
            var book = await _repository.GetBookByIdAsync(BookId, SchoolId);
            if (book == null) return NotFound(new { message = "No data found" });
            return Ok(book);
        }

        [HttpPost("Add-Book")]
        public async Task<ActionResult<BookGetDTO>> CreateBook([FromBody] BookCreateDTO bookDto)
        {
            if (bookDto == null)
            {
                return BadRequest(new { message = "Book data cannot be null." });
            }

            try
            {
                var createdBook = await _repository.CreateBookAsync(bookDto);
                return Ok(createdBook);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, "An error occurred while saving the book to the database.");
            }

        }

        [HttpPut("update-book/{BookId:int}")]
        public async Task<IActionResult> UpdateBook([FromRoute] int BookId, [FromBody] BookCreateDTO bookDto)
        {
            if (BookId <= 0)
            {
                return BadRequest(new { message = "Invalid book ID." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updatedBook = await _repository.UpdateBookAsync(BookId, bookDto);
                // If you want to return the updated BookGetDTO
                var updatedBookDto = new BookCreateDTO
                {
                    Title = bookDto.Title,
                    Author = bookDto.Author,
                    ISBN = bookDto.ISBN,
                    BookPrice = bookDto.BookPrice,
                    Genre = bookDto.Genre,
                    TotalCount = bookDto.TotalCount,
                    AvailableCount = bookDto.AvailableCount,
                    //Status = bookDto.Status,
                    Year = bookDto.Year,
                    SchoolId = bookDto.SchoolId,

                };

                return Ok(updatedBookDto);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpDelete("delete-book/{BookId:int}")]
        public async Task<IActionResult> DeleteBook([FromRoute] int BookId)
        {
            var deleted = await _repository.DeleteBookAsync(BookId);
            if (!deleted) return NotFound();
            //return NoContent();
            return Ok(new { message = "Book deleted!" });
        }

      

        [HttpPost("AddBorrower-Transaction")]
        public async Task<IActionResult> CreateTransaction([FromBody] TransactionContactCreateDTO transactionContactDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var transaction = await _repository.CreateTransactionAsync(transactionContactDTO);
                return CreatedAtAction(nameof(CreateTransaction), new { id = transaction.TransactionId }, transaction);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error creating transaction: " + ex.Message);
            }
        }
        [HttpGet("GetAllBorrow-Contacts/{schoolId:int}/{academicyearId:int}")]
        public async Task<IActionResult> GetAll(int schoolId,int academicyearId)
        {
            var transactionDtos = await _repository.GetAllBorrowContactsAsync( schoolId,academicyearId);
            return Ok(transactionDtos);
        }


        [HttpGet("get-borrowerbyid/{BorrowerId:int}")]

        public async Task<IActionResult> GetTransactionById([FromRoute] int BorrowerId)
        {
            var transaction = await _repository.GetTransactionByIdAsync(BorrowerId);
            if (transaction == null)
            {
                return NotFound(new { message = "No data found" });
            }
            return Ok(transaction);
        }
        [HttpPost("Book-Return")]
        public async Task<IActionResult> ReturnBook(int transactionId)
        {
            var (result, fine, retrievedBorrowerName, bookName) = await _repository.ReturnBookAsync(transactionId);

            if (result)
            {
                return Ok(new { message = "Book returned successfully.", fine, borrowerName = retrievedBorrowerName, bookName });
            }
            else
            {
                return NotFound(new { message = "Transaction not found or book already returned." });
            }
        }
        [HttpPut("update-BorrowerContact/{BorrowerId:int}")]

        public async Task<IActionResult> UpdateBorrowerTransactions(int BorrowerId, [FromBody] updateBorrowerTransactionsCreateDTO transactions)
        {
            if (transactions == null)
            {
                return BadRequest(new { message = "Transaction data is required." });
            }

            try{
            var updatedTransaction = await _repository.UpdateTransactionAsync(BorrowerId, transactions);

            if (updatedTransaction == null)
            {
                return NotFound(new { message = $"Transaction with id {BorrowerId} not found." });
            }

            return Ok(updatedTransaction);
            }
            catch(Exception ex){
                return StatusCode(StatusCodes.Status400BadRequest,new {message=ex.Message});
            }
        }

        [HttpDelete("delete-borrower-contact/{BorrowerId:int}")]
        public async Task<IActionResult> DeleteBookTransaction([FromRoute] int BorrowerId)
        {
            var deleted = await _repository.DeleteTransactionAsync(BorrowerId);
            if (!deleted) return NotFound(new { message = $"Book transaction with ID {BorrowerId} has not returned the book yet, so deletion cannot be completed." });

            return Ok(new { message = "Data deleted" });
        }

        //******************************************TEACHER SIDE***********************************************//

        [HttpGet("GetAllBooks/{teacherId}")]
        public async Task<ActionResult<List<TeachersBooksDTO>>> GetAllBooksAsync(string teacherId)
        {
            if (string.IsNullOrEmpty(teacherId))
            {
                return BadRequest("Teacher ID cannot be null or empty.");
            }

            // Fetch books for the specified teacherId
            var books = await _repository.GetAllBooksByTeacherIdAsync(teacherId);

            if (books == null || !books.Any())
            {
                return NotFound("No books found.");
            }

            return Ok(books);
        }

        [HttpGet("Get-teachers-BorrowerContacts-by-TeacherId/{TeacherId}")]
        public async Task<ActionResult<List<StudentsBorrowersDTO>>> GetBorrowContactsStudent([FromRoute] string TeacherId)
        {
            // Validate the provided Teacherid
            if (string.IsNullOrEmpty(TeacherId))
            {
                return BadRequest("Invalid parameters. Please provide a valid StudentId.");
            }

            // Fetch the borrower contacts from the repository
            var result = await _repository.GetTeachersBorrowContactsByTeacherAsync(TeacherId);

            // Check if no contacts were found
            if (result == null || !result.Any())
            {
                return NotFound("No borrowing contacts found for the specified criteria.");
            }

            // Return the list of student borrower contacts
            return Ok(result);
        }

        [HttpGet("Get-Teacher-Overdue-Details-By-TeacherId/{TeacherId}")]
        public async Task<IActionResult> GetStudentsOverdued([FromRoute] string TeacherId)


        {
            if (string.IsNullOrEmpty(TeacherId))
            {
                return BadRequest("Invalid parameters. Please provide valid assignTeacherId, classId and divisionId.");
            }

            var result = await _repository.GetTeacherFineAsync(TeacherId);

            // Check if result is null or has no items
            if (result == null)
            {
                return NotFound("No overdue borrowers found.");
            }

            return Ok(result);
        }


        [HttpGet("GetAllStudentsBorrowerContacts-by-class-TeacherId/{AssignTeacherId}")]
        public async Task<IActionResult> GetAllBorrowContacts([FromRoute] string AssignTeacherId)
          
        {
            if (AssignTeacherId is null)
            {
                return BadRequest("Invalid parameters. Please provide valid assignTeacherId");
            }

            var result = await _repository.GetAllStudentsBorrowContactsAsync(AssignTeacherId);

            // Check if result is null or has no items
            if (result == null || !result.Any())
            {
                return NotFound("No borrowing contacts found for the specified criteria.");
            }

            return Ok(result);
        }

        
        [HttpGet("GetAllStudentsOverdueDetails-ClassTeacherId/{AssignTeacherId}")]
        public async Task<IActionResult> GettAllStudentsOverdued([FromRoute] string AssignTeacherId)

          


        {
            if (AssignTeacherId is null)
            {
                return BadRequest("Invalid parameters. Please provide valid assignTeacherId, classId and divisionId.");
            }

            var result = await _repository.GetAllStudentsFineAsync(AssignTeacherId);

            // Check if result is null or has no items
            if (result == null || !result.Any())
            {
                return NotFound("No overdue borrowers found.");
            }

            return Ok(result);
        }

        //*********************************STUDENT/PARENT SIDE********************************//

        [HttpGet("Get-All-Books-by-studentId/{studentId:int}")]
        public async Task<ActionResult<List<BookGetDTO>>> GetAllBooksByStudentId(int studentId)
        {
            // Check if the studentId is less than or equal to zero
            if (studentId <= 0)
            {
                return BadRequest("Student ID must be a positive integer.");
            }

            // Fetch books for the specified studentId
            var books = await _repository.GetAllBooksByStudentIdAsync(studentId);

            if (books == null || !books.Any())
            {
                return NotFound("No books found.");
            }

            return Ok(books);
        }

        [HttpGet("Get-Students-BorrowerContacts-by-studentId/{StudentId:int}")]
        public async Task<ActionResult<List<StudentsBorrowersDTO>>> GetBorrowContactsStudent([FromRoute] int StudentId)
        {
            // Validate the provided StudentId
            if (StudentId <= 0)
            {
                return BadRequest("Invalid parameters. Please provide a valid StudentId.");
            }

            // Fetch the borrower contacts from the repository
            var result = await _repository.GetStudentsBorrowContactsAsync(StudentId);

            // Check if no contacts were found
            if (result == null || !result.Any())
            {
                return NotFound("No borrowing contacts found for the specified criteria.");
            }

            // Return the list of student borrower contacts
            return Ok(result);
        }

        [HttpGet("Get-Student-Overdue-Details-StudentId/{studentId:int}")]
        public async Task<ActionResult<List<StudentsBorrowersDTO>>> GetStudentsOverdued([FromRoute] int studentId)


        {
            if (studentId <= 0)
            {
                return BadRequest("Invalid parameters. Please provide valid assignTeacherId, classId and divisionId.");
            }

            var result = await _repository.GetStudentFineAsync(studentId);

            // Check if result is null or has no items
            if (result == null)
            {
                return NotFound("No overdue borrowers found.");
            }

            return Ok(result);
        }
       [HttpGet("total-books-by-schoolId/{schoolId:int}")]
       public async Task<IActionResult>GettotalbooksAsync(int schoolId)
        {
            var count = await _repository.GetbookdetailAsync(schoolId);
            return Ok(new { Totalbooks = count });
        }


        [HttpGet("borrowed-overduebooks-details")]
        public async Task<IActionResult> GetBorrowSummary([FromQuery] int schoolId, [FromQuery] int academicYearId)
        {
            var (borrowedCount, overdueCount) = await _repository.GetBorrowedAndOverdueCountsAsync(schoolId, academicYearId);

            return Ok(new
            {
                borrowedBookCount = borrowedCount,
                overdueBookCount = overdueCount
            });
        }

    }


}


