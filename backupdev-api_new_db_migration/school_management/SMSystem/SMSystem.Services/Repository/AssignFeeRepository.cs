using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AssignFeeDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;


namespace SMSystem.Services.Repository
{
    public class AssignFeeRepository: AssignFeeInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public AssignFeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<AssignFee> CreateAssignFeeAsync(AssignFee assignFee)
        {
            School? school = await _context.Schools.FindAsync(assignFee.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");

            // Add AssignFee record
            await _context.AssignFees.AddAsync(assignFee);
            await _context.SaveChangesAsync();

            // Find all students in the assigned Class & Division
            List<Student> students = await _context.Students
                .Where(s => s.ClassId == assignFee.ClassId && s.DivisionId == assignFee.DivisionId)
                .ToListAsync();

            // Create StudentFeeTransaction entries for each student
            List<StudentFeeTransaction> studentFeeTransactions = students.Select(student => new StudentFeeTransaction
            {
                StudentId = student.StudentId,
                AssignFeeId = assignFee.AssignFeeId,
                AssignedAmount = assignFee.TotalFee, // Automatically calculate the fee
                PaidAmount = 0, // Initially unpaid
                PendingAmount = assignFee.TotalFee, // Full fee is pending
                DueDate = assignFee.DueDate.ToDateTime(TimeOnly.MinValue),
                DiscountPercentage = assignFee.DiscountPercentage ?? 0,
                GSTPercentage = assignFee.GSTPercentage ?? 0,
                LateFee = assignFee.LateCharge ?? 0,
                Status = "Pending",
                InstallmentStatus = "0 of 10 Paid",
                CreatedAt = DateTime.UtcNow
            }).ToList();

            // Add all StudentFeeTransaction records in a single batch
            await _context.StudentFeeTransactions.AddRangeAsync(studentFeeTransactions);
            await _context.SaveChangesAsync();

            assignFee = await _context.AssignFees
        .Include(af => af.FeeType)  // Include FeeType in the returned AssignFee
        .FirstOrDefaultAsync(af => af.AssignFeeId == assignFee.AssignFeeId);

            return assignFee;
        }


        public async Task<string?> DeleteAssignFeeAsync(int id)
        {
            var cls = await _context.AssignFees
                .Include(c => c.School)
                .FirstOrDefaultAsync(c => c.AssignFeeId == id);

            if (cls is null)
            {
                return "AssignFee not found.";
            }

            // Safe to delete the AssignFee
            _context.AssignFees.Remove(cls);
            await _context.SaveChangesAsync();

            return "AssignFee deleted successfully.";
        }


        public async Task<List<AssignFee>> GetAllAsync(int schoolId)
        {

            return await _context.AssignFees

                                .Include(c => c.School!)
                                .Where(c => c.SchoolId == schoolId)
                                .ToListAsync();

        }

        public async Task<AssignFee?> GetAssignFeeByIdAsync(int id)
        {
            var cls = await _context.AssignFees.FirstOrDefaultAsync(c => c.AssignFeeId == id);

            if (cls == null) return null;

            return cls;

        }

        public async Task<AssignFee?> UpdateAssignFeeAsync(int id, AssignFee _AssignFee)
        {
            School? school = await _context.Schools.FindAsync(_AssignFee.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            var cls = await _context.AssignFees.FirstOrDefaultAsync(c => c.AssignFeeId == id);
            if (cls is null) return null;

            cls.FeeAmount = _AssignFee.FeeAmount;
            cls.DueDate = _AssignFee.DueDate;
            cls.OtherFeeName= _AssignFee.OtherFeeName;
            cls.Description= _AssignFee.Description;
            cls.ClassId = _AssignFee.ClassId;
            cls.DivisionId = _AssignFee.DivisionId;
            cls.AcademicYearId = _AssignFee.AcademicYearId;
            cls.SchoolId = _AssignFee.SchoolId;
            cls.FeeTypeId = _AssignFee.FeeTypeId;
            cls.ExtraFee = _AssignFee.ExtraFee;
            cls.LateCharge = _AssignFee.LateCharge;
            cls.DiscountPercentage = _AssignFee.DiscountPercentage;
            cls.GSTPercentage = _AssignFee.GSTPercentage;



            await _context.SaveChangesAsync();
            cls = await _context.AssignFees
        .Include(af => af.FeeType)  // Include FeeType in the returned AssignFee
        .FirstOrDefaultAsync(af => af.AssignFeeId == cls.AssignFeeId);

            return cls;

        }

        public async Task<IEnumerable<AssignFee>> GetFeeDetailsByStudentIdAsync(int studentId, DateTime? startDate, DateTime? endDate, int? academicYearId)
        {
            var query = _context.AssignFees
                .Where(f => _context.Students
                    .Any(s => s.StudentId == studentId
                              && s.ClassId == f.ClassId
                              && s.DivisionId == f.DivisionId));

            if (startDate.HasValue)
                query = query.Where(f => f.CreatedDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(f => f.CreatedDate <= endDate.Value);

            if (academicYearId.HasValue)
                query = query.Where(f => f.AcademicYearId == academicYearId.Value);

            return await query
                .Include(f => f.AcademicYear)
                .Include(f => f.FeeType)
                .Include(f => f.Class)
                .Include(f => f.Division)
                .ToListAsync();
        }


        public async Task<List<StudentFeeTransactionDTO>> GetStudentFeeTransactionsAsync(int? schoolId, int? academicYearId)
        {
            var query = _context.StudentFeeTransactions
                .Include(sft => sft.AssignFee)
                .Include(sft => sft.OrderDetails)
                .AsQueryable();

            if (schoolId.HasValue)
            {
                query = query.Where(sft => sft.Student.SchoolId == schoolId.Value);
            }

            if (academicYearId.HasValue)
            {
                query = query.Where(sft => sft.Student.AcademicYearId == academicYearId.Value);
            }

            return await query.Select(sft => new StudentFeeTransactionDTO
            {
                StudentFeeTransactionId = sft.StudentFeeTransactionId,
                StudentId = sft.StudentId,
                AssignFeeId = sft.AssignFeeId,
                AssignedAmount = sft.AssignedAmount,
                PaidAmount = sft.PaidAmount,
                PendingAmount = sft.PendingAmount,
                //DueDate = sft.DueDate,
                LastPaidOn = sft.LastPaidOn,
                Status = sft.Status,
                InstallmentStatus = sft.InstallmentStatus,

                AssignFee = new AssignFeeDTO
                {
                    AssignFeeId = sft.AssignFee.AssignFeeId,
                    FeeAmount = sft.AssignFee.FeeAmount,
                    DueDate = sft.AssignFee.DueDate,
                    Description = sft.AssignFee.Description,
                    SchoolId = sft.AssignFee.SchoolId,
                    AcademicYearId = sft.AssignFee.AcademicYearId,
                    ExtraFee = sft.AssignFee.ExtraFee,
                    LateCharge = sft.AssignFee.LateCharge,
                    DiscountPercentage = sft.AssignFee.DiscountPercentage,
                    GSTPercentage = sft.AssignFee.GSTPercentage,
                    TotalFee = sft.AssignFee.TotalFee
                },

                OrderDetails = sft.OrderDetails != null ? new OrderDetailsDTO
                {
                    OrderDetailsId = sft.OrderDetails.OrderDetailsId,
                    OrderId = sft.OrderDetails.OrderId,
                    Amount = sft.OrderDetails.Amount,
                    Status = sft.OrderDetails.Status,
                    PaymentCaptureId =sft.OrderDetails.PaymentCaptureId
                } : null
            }).ToListAsync();
        }




        // Get student fee transactions by StudentId
        public async Task<List<StudentFeeTransactionDTO>> GetStudentFeeTransactionsByStudentIdAsync(
      int studentId,
      int? academicYearId,
      DateOnly? startDate,
      DateOnly? endDate, int? feeTypeId)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null) return new List<StudentFeeTransactionDTO>();

            var assignFeeQuery = _context.AssignFees
                .Where(f => f.ClassId == student.ClassId && f.DivisionId == student.DivisionId);
            if (feeTypeId.HasValue)
                assignFeeQuery = assignFeeQuery.Where(f => f.FeeTypeId == feeTypeId.Value);

            if (academicYearId.HasValue)
                assignFeeQuery = assignFeeQuery.Where(f => f.AcademicYearId == academicYearId.Value);

            if (startDate.HasValue)
                assignFeeQuery = assignFeeQuery.Where(f => f.DueDate >= startDate.Value);

            if (endDate.HasValue)
                assignFeeQuery = assignFeeQuery.Where(f => f.DueDate <= endDate.Value);

            var assignFees = await assignFeeQuery
                .Include(f => f.FeeType)
                .Include(f => f.AcademicYear)
                .Include(f => f.Class)
                .Include(f => f.Division)
                .Include(f => f.School)
                .ToListAsync();

            var transactions = await _context.StudentFeeTransactions
                .Include(t => t.OrderDetails)
                .Where(t => t.StudentId == studentId)
                .ToListAsync();

            var result = assignFees.Select(assignFee =>
            {
                var transaction = transactions.FirstOrDefault(t => t.AssignFeeId == assignFee.AssignFeeId);

                return new StudentFeeTransactionDTO
                {
                    StudentFeeTransactionId = transaction?.StudentFeeTransactionId ?? 0,
                    StudentId = studentId,
                    AdmissionPrefix =  student.AdmissionPrefix,
                    AdmissionNumber = student.AdmissionNumber,
                    StudentName = $"{student.FirstName} " +
              $"{(string.IsNullOrWhiteSpace(student.MiddelName) ? "" : student.MiddelName + " ")}" +
              $"{student.LastName}",
                    ClassName = student.Class?.Name,
                    DivisionName =student.Division?.Name,
                    AssignFeeId = assignFee.AssignFeeId,
                    AssignedAmount = transaction?.AssignedAmount ?? assignFee.TotalFee,
                    PaidAmount = transaction?.PaidAmount ?? 0,
                    PendingAmount = transaction?.PendingAmount ?? assignFee.TotalFee,
                   //DueDate= transaction?.DueDate ?? assignFee.DueDate.ToDateTime(TimeOnly.MinValue),
                    LastPaidOn = transaction?.LastPaidOn,
                    Status = transaction?.Status ??"Pending",
                    InstallmentStatus = transaction?.InstallmentStatus ?? "0 of 0 Paid",

                    AssignFee = new AssignFeeDTO
                    {
                        AssignFeeId = assignFee.AssignFeeId,
                        FeeAmount = assignFee.FeeAmount,
                        feetypeId=assignFee.FeeTypeId,
                        feetypename=assignFee.FeeType.FeeName,
                        DueDate = assignFee.DueDate,
                        Description = assignFee.Description,
                        SchoolId = assignFee.SchoolId,
                        SchoolName = assignFee.School?.SchoolName ?? string.Empty,
                        SchoolEmail = assignFee.School?.Email ?? string.Empty,
                        SchoolAddress = assignFee.School?.Address ?? string.Empty,
                        Schoolcity=assignFee.School?.City??string.Empty,
                        schoollogo=assignFee.School?.Logo??string.Empty,
                        schoolnumber=assignFee.School?.MobileNumber,
                        schoolpincode=assignFee.School?.PinCode,
                        MobileNumber = assignFee.School?.MobileNumber ?? string.Empty,
                        principalphone = assignFee.School?.principalphone ?? string.Empty,
                        //StartDate = assignFee.AcademicYear.StartDate,
                        //EndDate = assignFee.AcademicYear.EndDate,
                        AcademicYearId = assignFee.AcademicYearId,
                        AcademicyearName= assignFee.AcademicYear != null
    ? $"{assignFee.AcademicYear.StartDate.Year}-{assignFee.AcademicYear.EndDate.Year}"
    : string.Empty,
                        ExtraFee = assignFee.ExtraFee,
                        LateCharge = assignFee.LateCharge,
                        GSTPercentage = assignFee.GSTPercentage,
                        DiscountPercentage = assignFee.DiscountPercentage,
                        TotalFee = assignFee.TotalFee
                    },

                    OrderDetails = (transaction != null && transaction.OrderDetails != null) ? new OrderDetailsDTO
                    {
                        OrderDetailsId = transaction.OrderDetails.OrderDetailsId,
                        OrderId = transaction.OrderDetails.OrderId,
                        Amount = transaction.OrderDetails.Amount,
                        Status = transaction.OrderDetails.Status,
                        paymentmethod = transaction.OrderDetails.PaymentMethod,
                        PaymentCaptureId = transaction.OrderDetails.PaymentCaptureId
                    } : null

                };
            }).ToList();

            return result;
        }

        public async Task<List<SchoolEarningPendingDto>> GetMonthlyEarningsPendings(int schoolId, int year)
        {
            var data = await _context.StudentFeeTransactions
                .Include(t => t.Student)
                .Where(t => t.Student.SchoolId == schoolId && t.DueDate.Year == year)
                .ToListAsync();

            var result = Enumerable.Range(1, 12)
                .Select(month => new SchoolEarningPendingDto
                {
                    Month = month,
                    Earnings = data
                        .Where(t => t.LastPaidOn.HasValue &&
                                    t.LastPaidOn.Value.Year == year &&
                                    t.LastPaidOn.Value.Month == month)
                        .Sum(t => t.PaidAmount),

                    Pendings = data
                        .Where(t => t.DueDate.Month == month && t.Status != "Paid")
                        .Sum(t => t.PendingAmount)
                })
                .ToList();

            return result;
        }



    }
}
