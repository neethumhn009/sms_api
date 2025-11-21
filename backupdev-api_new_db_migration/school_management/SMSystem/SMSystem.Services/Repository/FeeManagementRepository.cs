using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class FeeManagementRepository : IFeeManagement
    {
        private readonly ApplicationDbContext _context;
        public FeeManagementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // adding payment history of student fees
        public async Task<PaymentHistory> AddPaymentHistoryAsync(int studentId, int studentFeeId, PaymentHistory paymentHistory)
        {
            StudentFee? studentFee = await _context.StudentFees
                                .FirstOrDefaultAsync(sf => sf.StudentFeeId == studentFeeId && sf.StudentId == studentId);

            if (studentFee == null) return null;

            Student? student = await _context.Students
                                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null) return null;

            paymentHistory.StudentFeeId = studentFeeId;
            await _context.PaymentHistories.AddAsync(paymentHistory);

            // calculating the paid amount and remining amount
            studentFee.TotalPaidAmount += paymentHistory.AmountPaid;
            studentFee.RemainingAmount = studentFee.TotalFeeAmount - studentFee.TotalPaidAmount;

            // changing the payment status

            if (studentFee.TotalPaidAmount == studentFee.TotalFeeAmount)
            {
                studentFee.PaymentStatus = Entity.Models.Shared.PaymentStatus.Completed;
            }
            else if (studentFee.TotalPaidAmount < studentFee.TotalFeeAmount)
            {
                studentFee.PaymentStatus = Entity.Models.Shared.PaymentStatus.Partialy;
            }
            else
            {
                studentFee.PaymentStatus = Entity.Models.Shared.PaymentStatus.Pending;
            }

            await _context.SaveChangesAsync();
            return paymentHistory;
        }

        //get student fee details
        public async Task<StudentFee?> GetStudentFeeDetailsAsync(int studentFeeId, int studentId)
        {
            StudentFee? studentFee = await _context.StudentFees
                                .Include(sf => sf.PaymentHistories)
                                .Include(sf => sf.FeeType)
                                .FirstOrDefaultAsync(sf => sf.StudentFeeId == studentFeeId && sf.StudentId == studentId);

            if (studentFee == null) return null;

            return studentFee;

        }

        // get all student fees
        public async Task<List<StudentFee>> GetStudentFeesAsync(int schoolId, int studentId)
        {
            School? school = await _context.Schools.FindAsync(schoolId);
            if (school == null) return null;

            Student? student = await _context.Students.FindAsync(studentId);
            if (student == null) return null;

            List<StudentFee> studentFees = await _context.StudentFees
                .Include(sf => sf.Student)
                .Include(sf => sf.FeeType)
                .Where(sf => sf.StudentId == studentId && sf.SchoolId == schoolId)

                .ToListAsync();

            return studentFees;
        }


    }
}
