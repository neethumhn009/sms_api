using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class PaymentTypeRepository : PaymentTypeInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public PaymentTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PaymentType>> GetAllAsync(int schoolId)
        {
            return await _context.Set<PaymentType>()
                                 .Where(pt => pt.SchoolId == schoolId)
                                 .Include(f => f.AcademicYear)
                                 .ToListAsync();
        }

        public async Task<PaymentType?> GetPaymentTypeByIdAsync(int id)
        {
            return await _context.Set<PaymentType>().FindAsync(id);
        }

        public async Task<PaymentType> CreatePaymentTypeAsync(PaymentType paymenttype)
        {
            var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == paymenttype.SchoolId);
            if (school is null) throw new Exception("school details not found");

            var existingPaymentType = await _context.PaymentType.FirstOrDefaultAsync(pt => pt.Name.ToLower() == paymenttype.Name.ToLower() && pt.SchoolId == paymenttype.SchoolId);
            if (existingPaymentType is not null) throw new Exception("payment name already existis ");

            await _context.PaymentType.AddAsync(paymenttype);
            await _context.SaveChangesAsync();
            return await _context.PaymentType
                .Include(e => e.AcademicYear)
                .Include(e => e.School)
                .FirstOrDefaultAsync(e => e.PaymentTypeId == paymenttype.PaymentTypeId);
        }

        public async Task<PaymentType?> UpdatePaymentTypetAsync(int id, PaymentType paymenttype)
        {
            var existingPaymentType = await _context.Set<PaymentType>().FindAsync(id);
            if (existingPaymentType == null)
            {
                return null;
            }

            existingPaymentType.Name = paymenttype.Name;
            existingPaymentType.Type = paymenttype.Type;
            existingPaymentType.AcademicYearId = paymenttype.AcademicYearId;


            await _context.SaveChangesAsync();

            return existingPaymentType;
        }

        public async Task<PaymentType?> DeletePaymentTypeAsync(int id)
        {
            var paymentType = await _context.Set<PaymentType>().FindAsync(id);
            if (paymentType == null)
            {
                return null;
            }

            _context.Set<PaymentType>().Remove(paymentType);
            await _context.SaveChangesAsync();

            return paymentType;
        }

        public async Task<PaymentType> GetPaymentTypeByIdAndAcademicYearAsync(int paymentTypeId, int academicYearId)
        {
            var dbAcademicYear = await _context.PaymentType
                .Include(f => f.AcademicYear)
                .FirstOrDefaultAsync(ay => ay.PaymentTypeId == paymentTypeId && ay.AcademicYearId == academicYearId);
            if (dbAcademicYear == null)
                throw new KeyNotFoundException("AcademicYear not found.");
            return dbAcademicYear;
        }
    }
}
