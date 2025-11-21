using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class FeeTypeRepository : FeeTypeInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly DivisionInterface _Division;
        private readonly ClassInterface _Class;

        public FeeTypeRepository(ApplicationDbContext context, DivisionInterface division, ClassInterface _class, StudentInterface student)
        {
            _context = context;
            _Division = division;
            _Class = _class;


        }

        public async Task<List<Entity.Models.FeeType>> GetAllAsync(int schoolId)
        {
            return await _context.FeeType
                .Include(i => i.AcademicYear)
                .Where(ft => ft.SchoolId == schoolId)
                .ToListAsync();
        }

        public async Task<Entity.Models.FeeType?> GetFeeTypeByIdAsync(int id)
        {
            return await _context.FeeType
                .Include(f => f.AcademicYear)
                .FirstOrDefaultAsync(f => f.FeeTypeId == id);
        }

        public async Task<Entity.Models.FeeType> CreateFeeTypeAsync(Entity.Models.FeeType feeType)
        {
            _context.FeeType.Add(feeType);
            await _context.SaveChangesAsync();
            return await _context.FeeType
                .Include(f => f.AcademicYear) 
                .FirstOrDefaultAsync(f => f.FeeTypeId == feeType.FeeTypeId);
        }

        public async Task<Entity.Models.FeeType?> UpdateFeeTypeAsync(int Id, Entity.Models.FeeType updatedFeeType)
        {
            var existingFeeType = await _context.FeeType.FindAsync(Id);
            if (existingFeeType == null)
            {
                return null;
            }

            // Update only the necessary fields
            existingFeeType.FeeName = updatedFeeType.FeeName;
            existingFeeType.FeeTerm = updatedFeeType.FeeTerm;
            existingFeeType.AcademicYearId = updatedFeeType.AcademicYearId;

            // Mark entity as modified
            _context.FeeType.Update(existingFeeType);
            await _context.SaveChangesAsync();

            return existingFeeType;
        }



        public async Task<Entity.Models.FeeType?> DeleteFeeTypeAsync(int id)
        {
            var feeType = await _context.FeeType.FindAsync(id);
            if (feeType == null)
            {
                return null;
            }

            _context.FeeType.Remove(feeType);
            await _context.SaveChangesAsync();
            return feeType;
        }

        //public async Task<bool?> PublishFeeType(int feetypeId, bool isPublish)
        //{
        //    Retrieve the FeeType and ensure it exists
        //   var feetype = await _context.FeeType.FirstOrDefaultAsync(ft => ft.FeeTypeId == feetypeId);
        //    if (feetype == null) return null;

        //    Update FeeStatus based on isPublish
        //    feetype.FeeStatus = isPublish ? FeeTypeStatus.Publish : FeeTypeStatus.Draft;

        //    Save FeeType status change
        //    await _context.SaveChangesAsync();

        //    If publishing, handle StudentFee creation
        //    if (isPublish)
        //    {
        //        var students = await _context.Students
        //            .Where(s => s.ClassId == feetype.ClassId && s.DivisionId == feetype.DivisionId)
        //            .ToListAsync();

        //        var studentFees = new List<StudentFee>();

        //        Check for existing StudentFees in a single query

        //       var existingStudentFees = await _context.StudentFees
        //           .Where(sf => students.Select(s => s.StudentId).Contains(sf.StudentId) && sf.FeeTypeId == feetype.FeeTypeId)
        //           .ToListAsync();

        //        var existingStudentFeeIds = existingStudentFees.Select(sf => sf.StudentId).ToHashSet();

        //        Create new StudentFees only for those who don't already have one
        //        foreach (var student in students)
        //            {
        //                if (!existingStudentFeeIds.Contains(student.StudentId))
        //                {
        //                    var newStudentFee = new StudentFee
        //                    {
        //                        FeeTypeId = feetype.FeeTypeId,
        //                        StudentId = student.StudentId,
        //                        TotalFeeAmount = feetype.FeeAmount,
        //                        RemainingAmount = feetype.FeeAmount,
        //                        PaymentStatus = PaymentStatus.Pending,  // Default to pending
        //                        SchoolId = feetype.SchoolId,
        //                    };
        //                    studentFees.Add(newStudentFee);
        //                }
        //            }

        //        Add and save the new StudentFee entries
        //        if (studentFees.Any())
        //        {
        //            await _context.StudentFees.AddRangeAsync(studentFees);
        //            await _context.SaveChangesAsync();

        //        }
        //        return true;
        //    }

        //    return false;

        //}

        public async Task<Entity.Models.FeeType> GetFeeTypeByIdAndAcademicYearAsync(int feeTypeId, int academicYearId)
        {
            // Check if FeeType exists
            var feeType = await _context.FeeType.FirstOrDefaultAsync(f => f.FeeTypeId == feeTypeId);
            var academicYear = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == academicYearId);

            // Handle different missing cases
            if (feeType == null && academicYear == null)
                throw new KeyNotFoundException("Academic Year and Fee Type are not found.");

            if (feeType == null)
                throw new KeyNotFoundException("Fee Type not found.");

            if (academicYear == null)
                throw new KeyNotFoundException("Academic Year not found.");

            // Fetch FeeType with AcademicYear if both exist
            var result = await _context.FeeType
                .Include(f => f.AcademicYear)
                .FirstOrDefaultAsync(f => f.FeeTypeId == feeTypeId && f.AcademicYear.AcademicYearId == academicYearId);

            if (result == null)
                throw new KeyNotFoundException("Fee Type not found for the given Academic Year.");

            return result;
        }


        //public async Task<IEnumerable<FeeType>> GetFeeDetailsByStudentIdAsync(int studentId)
        //{
        //    return await _context.FeeType
        //        .Where(f => _context.Students
        //            .Any(s => s.StudentId == studentId
        //                      && s.ClassId == f.ClassId
        //                      && s.DivisionId == f.DivisionId))
        //        .Include(f => f.AcademicYear)
        //        .Include(f => f.ExtraFee)
        //        .Include(f => f.Class)
        //        .Include(f => f.Division)
        //        .ToListAsync();
        //}
    }
}


