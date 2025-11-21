using System;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Org.BouncyCastle.Crypto.Engines;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.HolidayDTO;
using SMSystem.Entity.ModelDTO.SubjectDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Common.Exceptions;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class HolidayRepository : IHolidayRepository
    {
        private readonly ApplicationDbContext _context;
        public HolidayRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Holiday> CreateAsync(Holiday holiday, CancellationToken cancellationToken)
        {
            _context.Holidays.Add(holiday);
            await _context.SaveChangesAsync(cancellationToken);
            return holiday;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var holiday = await _context.Holidays.FindAsync(id);
            if (holiday == null)
                return false;

            _context.Holidays.Remove(holiday);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Holidays.AnyAsync(h => h.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Holiday>> GetAllAsync(int schoolId, CancellationToken cancellationToken)
        {
            return await _context.Holidays
                .Where(h => h.SchoolId == schoolId)
                .OrderBy(h => h.StartDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Holiday>> GetByDateRangeAsync(int schoolId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
        {
            return await _context.Holidays
                .Where(h => h.SchoolId == schoolId && 
                           h.StartDate >= startDate && 
                           h.EndDate <= endDate)
                .OrderBy(h => h.StartDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<Holiday?> GetByHolidayIdAsync(string holidayId, CancellationToken cancellationToken)
        {
            return await _context.Holidays
                .FirstOrDefaultAsync(h => h.HolidayId == holidayId, cancellationToken);
        }

        public async Task<Holiday?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Holidays
               .FirstOrDefaultAsync(h => h.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Holiday>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == studentId &&
                !s.IsDeleted &&
                s.School != null, cancellationToken);

            if (student == null)
            {
                throw new NoDataFoundException("Student not found");
            }
            var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == student.SchoolId, cancellationToken);
            if (school == null)
            {
                throw new NoDataFoundException("School not found");
            }

            var holidays = await _context.Holidays
            .Where(h => h.SchoolId == school.Id).ToListAsync(cancellationToken);

            return holidays;
        }

        public async Task<IEnumerable<Holiday>> GetByTypeAsync(string type, CancellationToken cancellationToken)
        {
            return await _context.Holidays
              .Where(h => h.Type == Enum.Parse<HolidayType>(type, true))
              .OrderBy(h => h.StartDate)
              .ToListAsync(cancellationToken);
        }

        public async Task<bool> HolidayIdExistsAsync(string holidayId, CancellationToken cancellationToken)
        {
            return await _context.Holidays.AnyAsync(h => h.HolidayId == holidayId, cancellationToken);
        }

        public async Task<Holiday?> UpdateAsync(int id, Holiday holiday, CancellationToken cancellationToken)
        {
            var existingHoliday = await _context.Holidays.FindAsync(id);
            if (existingHoliday == null)
                return null;

            existingHoliday.HolidayName = holiday.HolidayName;
            existingHoliday.Type = holiday.Type;
            existingHoliday.StartDate = holiday.StartDate;
            existingHoliday.EndDate = holiday.EndDate;
            existingHoliday.Remarks = holiday.Remarks;
            existingHoliday.HolidayId = holiday.HolidayId;

            await _context.SaveChangesAsync(cancellationToken);
            return existingHoliday;
        }

        public async Task<byte[]> GenerateholidayExcelAsync(int schoolId)
        {
            var list = await _context.Holidays.
                Where(s => s.SchoolId == schoolId).Select(a => new exportholidayDTO
                {
                    holidayId = a.HolidayId,
                    holidayname = a.HolidayName,
                    holidaytype = a.Type,
                    startdate = a.StartDate,
                    enddate=a.EndDate,
                   remarks=a.Remarks,


                }).ToListAsync();

            return holidayExcelHelper.ExportExcel(list);
        }
        public static class holidayExcelHelper
        {
            public static byte[] ExportExcel(List<exportholidayDTO> holidayList)
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Holiday Details");

                    // Add headers
                    worksheet.Cells[1, 1].Value = "S.No";
                    worksheet.Cells[1, 2].Value = "Holiday Id";
                    worksheet.Cells[1, 3].Value = "Holiday Name";
                    worksheet.Cells[1, 4].Value = "Holiday Type";
                    worksheet.Cells[1, 5].Value = "Start Date";
                    worksheet.Cells[1, 6].Value = "End Date";
                    worksheet.Cells[1, 7].Value = "Remarks";

                    // Make headers bold
                    using (var headerRange = worksheet.Cells[1, 1, 1, 7])
                    {
                        headerRange.Style.Font.Bold = true;
                    }

                    int row = 2;
                    int serial = 1;

                    foreach (var st in holidayList)
                    {
                        worksheet.Cells[row, 1].Value = serial; // Serial number
                        worksheet.Cells[row, 2].Value = st.holidayId;
                        worksheet.Cells[row, 3].Value = st.holidayname;
                        worksheet.Cells[row, 4].Value = st.holidaytype;

                        // StartDate with formatting
                        worksheet.Cells[row, 5].Value = st.startdate;
                        worksheet.Cells[row, 5].Style.Numberformat.Format = "dd-MM-yyyy";

                        // EndDate with formatting
                        worksheet.Cells[row, 6].Value = st.enddate;
                        worksheet.Cells[row, 6].Style.Numberformat.Format = "dd-MM-yyyy";

                        worksheet.Cells[row, 7].Value = st.remarks;

                        row++;
                        serial++;
                    }

                    // Autofit all columns
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    return package.GetAsByteArray();
                }
            }
        }

    }

}
