using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.DesignationDTO;
using SMSystem.Entity.ModelDTO.SubjectDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class DesignationRepository : DesignationInterface
    {
        private readonly ApplicationDbContext _context;
        public DesignationRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Designation> CreateDesignationAsync(Designation designation)
        {
            await _context.Designations.AddAsync(designation);
            await _context.SaveChangesAsync();
            return designation;
        }

        public async Task<List<Designation>> GetAllAsync(int schoolId)
        {
            return await _context.Designations.Where(d => d.schoolid == schoolId).ToListAsync();
        }

        public async Task<Designation?> GetDesignationByIdAsync(int id)
        {
            var des = await _context.Designations.FirstOrDefaultAsync(d => d.DesignationId == id);
            if (des == null) return null;

            return des;

        }

        public async Task<Designation?> DeleteDesignationAsync(int id)
        {
            var des = await _context.Designations.FirstOrDefaultAsync(d => d.DesignationId == id);
            if (des == null) return null;

            // ✅ Check if the designation is referenced in other tables
            var hasStaffReferences = await _context.Staffs
                .AnyAsync(s => s.StaffDesignationId == id);

            var hasUserReferences = await _context.Users
                .AnyAsync(u => u.DesignationId == id);

            var hasDirectReports = await _context.DirectReports
                .AnyAsync(dr => dr.DesignationId == id);

            var hasDesignationRoles = await _context.DesignationRoles
                .AnyAsync(dr => dr.DesignationId == id);

            if (hasStaffReferences || hasUserReferences || hasDirectReports || hasDesignationRoles)
            {
                throw new Exception("Unable to delete the designation because it is referenced in other records.");
            }

            // If no references exist, proceed with deletion
            _context.Designations.Remove(des);
            await _context.SaveChangesAsync();
            return des;
        }

        public async Task<Designation?> UpdateDesignationAsync(int id, Designation _des)
        {
            var des = await _context.Designations.FirstOrDefaultAsync(d => d.DesignationId == id);
            if (des is null) return null;
            des.Name = _des.Name;

            await _context.SaveChangesAsync();

            return _des;
        }
        public async Task<byte[]> GeneratedesignationExcelAsync(int schoolId)
        {
            var list = await _context.Designations.

                Where(s => s.schoolid == schoolId).Select(a => new exportdesignationDTO
                {
                    designationname = a.Name

                }).ToListAsync();

            return designationExcelHelper.ExportExcel(list);
        }
        public static class designationExcelHelper
        {
            public static byte[] ExportExcel(List<exportdesignationDTO> List)
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Designation Details");

                    // Add headers
                    worksheet.Cells[1, 1].Value = "S.No";
                    worksheet.Cells[1, 2].Value = "Designation Name";



                    int row = 2;
                    int serial = 1;

                    foreach (var st in List)
                    {
                        worksheet.Cells[row, 1].Value = serial; // Serial number
                        worksheet.Cells[row, 2].Value = st.designationname;


                        using (var headerRange = worksheet.Cells[1, 1, 1, 2]) // Row 1, Col 1 to Row 1, Col 3
                        {
                            headerRange.Style.Font.Bold = true;

                            // optional background
                        }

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
