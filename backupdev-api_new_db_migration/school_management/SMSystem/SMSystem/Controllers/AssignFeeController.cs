using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AssignFeeDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Helpers;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignFeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AssignFeeInterface _AssignFeeInterface;
        public AssignFeeController(ApplicationDbContext context, AssignFeeInterface AssignFeeInterface)
        {
            _context = context;
            _AssignFeeInterface = AssignFeeInterface;

        }

        // GET: api/AssignFeees
        [HttpGet("get-all-AssignFee/{schoolId:int}")]
        public async Task<IActionResult> GetAssignFeees([FromRoute] int schoolId)
        {
            var AssignFeees = await _AssignFeeInterface.GetAllAsync(schoolId);
            var AssignFeeDTO = AssignFeees.Select(c => c.ToGetAssignFeeDTO());

            return Ok(AssignFeeDTO);
        }

        // GET: api/AssignFeees/5
        [HttpGet("get-AssignFee-by-id/{id:int}")]
        public async Task<IActionResult> GetAssignFee(int id)
        {

            var @AssignFee = await _AssignFeeInterface.GetAssignFeeByIdAsync(id);
            if (@AssignFee == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var AssignFeeDTO = @AssignFee.ToGetAssignFeeDTO();

            return Ok(AssignFeeDTO);
        }

        // POST: api/AssignFeees
        [HttpPost("create-AssignFee")]
        public async Task<IActionResult> CreateAssignFee([FromBody] CreateAssignFeeDTO AssignFeeDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                

                // Convert the DTO to the model
                var AssignFeeModel = AssignFeeDto.ToCreateAssignFeeDTO();

                // Create the AssignFee record
                await _AssignFeeInterface.CreateAssignFeeAsync(AssignFeeModel);

                return Ok(AssignFeeModel.ToGetAssignFeeDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        // PUT: api/AssignFeees/5
        [HttpPut("update-AssignFee/{id:int}")]
        public async Task<IActionResult> UpdateAssignFee(int id, CreateAssignFeeDTO @AssignFee)
        {
            try
            { // for both update and create Using the same body format 
                var clsModel = @AssignFee.ToCreateAssignFeeDTO();
                var clas = await _AssignFeeInterface.UpdateAssignFeeAsync(id, clsModel);
                if (clas == null) return NotFound(new { message = "No Data Found" });

                return Ok(clas.ToGetAssignFeeDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }
        // DELETE: api/AssignFeees/5
        [HttpDelete("delete-AssignFee/{id:int}")]
        public async Task<IActionResult> DeleteAssignFee(int id)
        {
            var cls = await _AssignFeeInterface.DeleteAssignFeeAsync(id);
            if (cls is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = cls });
        }

        [HttpGet("get-fee-by-student/{studentId:int}")]
        public async Task<IActionResult> GetFeeDetailsByStudentId(int studentId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] int? academicYearId)
        {
            var fees = await _AssignFeeInterface.GetFeeDetailsByStudentIdAsync(studentId, startDate, endDate, academicYearId);

            if (fees == null || !fees.Any())
                return NotFound(new { message = "No fee details found for the student." });

            var result = fees.Select(f => f.ToGetAssignFeeDTO());
            return Ok(result);
        }


        [HttpGet("get-student-fee-transactions")]
        public async Task<IActionResult> GetStudentFeeTransactions([FromQuery] int? schoolId, [FromQuery] int? academicYearId)
        {
            var transactions = await _AssignFeeInterface.GetStudentFeeTransactionsAsync(schoolId, academicYearId);

            if (transactions == null || transactions.Count == 0)
            {
                return NotFound(new { message = "No fee transactions found for the given filters." });
            }

            return Ok(transactions);
        }



        [HttpGet("get-student-fee-transactions/{studentId:int}")]
        public async Task<IActionResult> GetStudentFeeTransactionsByStudentId(
     int studentId,
     [FromQuery] int? academicYearId,
     [FromQuery] DateOnly? startDate,
     [FromQuery] DateOnly? endDate, [FromQuery] int? feeTypeId)
        {
            var transactions = await _AssignFeeInterface.GetStudentFeeTransactionsByStudentIdAsync(
                studentId, academicYearId, startDate, endDate,  feeTypeId);

            if (transactions == null || transactions.Count == 0)
            {
                return NotFound(new { message = "No fee transactions found for this student." });
            }

            return Ok(transactions);
        }

        [HttpGet("download-payment-details/{studentId}/{orderDetailsId}")]
        public async Task<IActionResult> DownloadPaymentDetails(int studentId, int orderDetailsId, string format = "pdf")
        {
            // Fetch the OrderDetails record based on studentId and orderDetailsId
            var orderDetails = await _context.OrderDetails
                .Where(od => od.StudentFeeTransactions.First().StudentId == studentId && od.OrderDetailsId == orderDetailsId && od.PaymentCaptureId != null)
                .FirstOrDefaultAsync();

            if (orderDetails == null)
            {
                return NotFound(new { message = "No payment details found for the specified student and order." });
            }

            // Fetch related student and payment details
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .FirstOrDefaultAsync();

            var paymentDetails = new PaymentDetailsDTO
            {
                PaymentCaptureId = orderDetails.PaymentCaptureId,
                AmountPaid = orderDetails.Amount,
                PaymentDate = orderDetails.CreatedAt,
                OrderDetailsId = orderDetails.OrderDetailsId
            };

            // You can map any other details here if needed

            // Map the data into a DTO or whatever structure is needed for your report
            var paymentReportDto = new PaymentReportDTO
            {
                PaymentCaptureId = paymentDetails.PaymentCaptureId,
                AmountPaid = paymentDetails.AmountPaid,
                PaymentDate = paymentDetails.PaymentDate,
                OrderDetailsId = paymentDetails.OrderDetailsId,
                OrderId = paymentDetails.OrderId
            };

            if (format.ToLower() == "json")
            {
                return Ok(paymentReportDto);
            }

            // Generate the PDF
            byte[] pdfBytes = GeneratePaymentDetailsPdf(paymentReportDto);
            return File(pdfBytes, "application/pdf", "PaymentDetailsReport.pdf");
        }

        private byte[] GeneratePaymentDetailsPdf(PaymentReportDTO paymentReportDto)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .AlignCenter()
                        .Text("Payment Details Report")
                        .FontSize(16)
                        .SemiBold();

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Order Details ID: {paymentReportDto.OrderDetailsId}");
                        col.Item().Text($"Order ID: {paymentReportDto.OrderId}");
                        col.Item().Text($"Payment Capture ID: {paymentReportDto.PaymentCaptureId}");
                        col.Item().Text($"Amount Paid: {paymentReportDto.AmountPaid}");
                        col.Item().Text($"Payment Date: {paymentReportDto.PaymentDate:MMMM dd, yyyy}");
                    });
                });
            }).GeneratePdf();
        }

        [HttpGet("get-school-earnings-pendings/{schoolId:int}/{year:int}")]
        public async Task<ActionResult<List<SchoolEarningPendingDto>>> GetSchoolEarningsPendings(int schoolId, int year)
        {
            try
            {
                var result = await _AssignFeeInterface.GetMonthlyEarningsPendings(schoolId, year);

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log exception
                return StatusCode(500, "An error occurred while generating report.");
            }
        }





    }
}
