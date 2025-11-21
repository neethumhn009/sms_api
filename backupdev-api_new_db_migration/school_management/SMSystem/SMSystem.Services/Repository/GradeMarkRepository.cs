using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.DesignationDTO;
using SMSystem.Entity.ModelDTO.GradeMarkDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class GradeMarkRepository:GradeMarkInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ExamTimeTableInterface _exm;

        // Constructor
        public GradeMarkRepository(ApplicationDbContext context, ExamTimeTableInterface exm)
        {
            _context = context;
            _exm = exm;
        }



        public async Task<GradeMark> CreateGradeMarkAsync(GradeMark grade)
        {
            var clss = await _exm.GetExamsAsync();

            // Check if a grade with the same name already exists for this school
            var existingGrade = await _context.GradeMark
                .FirstOrDefaultAsync(g => g.GradeName.ToLower() == grade.GradeName.ToLower() 
                                       && g.schoolid == grade.schoolid);

            if (existingGrade != null)
            {
                throw new InvalidOperationException($"Grade '{grade.GradeName}' already exists for this school.");
            }

            // Check for overlapping percentage ranges
            var overlappingGrade = await _context.GradeMark
                .Where(g => g.schoolid == grade.schoolid)
                .FirstOrDefaultAsync(g => (grade.PercentageFrom >= g.PercentageFrom && grade.PercentageFrom <= g.PercentageUpto) ||
                                       (grade.PercentageUpto >= g.PercentageFrom && grade.PercentageUpto <= g.PercentageUpto) ||
                                       (grade.PercentageFrom <= g.PercentageFrom && grade.PercentageUpto >= g.PercentageUpto));

            if (overlappingGrade != null)
            {
                throw new InvalidOperationException($"Percentage range {grade.PercentageFrom}-{grade.PercentageUpto}% overlaps with existing grade '{overlappingGrade.GradeName}' ({overlappingGrade.PercentageFrom}-{overlappingGrade.PercentageUpto}%).");
            }            

            // Validate percentage range
            if (grade.PercentageFrom > grade.PercentageUpto)
            {
                throw new InvalidOperationException("Percentage From cannot be greater than Percentage Upto.");
            }

            var lastStudent = await _context.GradeMark.OrderByDescending(s => s.GradeId).FirstOrDefaultAsync();
            await _context.GradeMark.AddAsync(grade);
            await _context.SaveChangesAsync();
            return grade;
        }

        public async Task<List<GradeMark>> GetAllAsync(int schoolId)
        {

            return await _context.GradeMark.Where(g=>g.schoolid==schoolId)
                .OrderBy(g => g.PercentageFrom)
                .ToListAsync();

        }

        public async Task<GradeMark?> GetGradeMarkByIdAsync(int id)
        {
            var txtb = await _context.GradeMark
                .FirstOrDefaultAsync(c => c.GradeId == id);

            if (txtb == null) return null;

            return txtb;

        }

        public async Task<GradeMark?> UpdateGradeMarkAsync(int Id, GradeMark grademark)
        {
            var txtk = await _context.GradeMark.FirstOrDefaultAsync(s => s.GradeId == Id);

            if (txtk is null) return null;

            // Check if a grade with the same name already exists for this school (excluding current grade)
            var existingGrade = await _context.GradeMark
                .FirstOrDefaultAsync(g => g.GradeName.ToLower().Trim() == grademark.GradeName.ToLower().Trim() 
                                   && g.schoolid == grademark.schoolid 
                                   && g.GradeId != Id);

            if (existingGrade != null)
            {
                throw new InvalidOperationException($"Grade '{grademark.GradeName}' already exists for this school.");
            }

            // Check for overlapping percentage ranges (excluding current grade)
            var overlappingGrade = await _context.GradeMark
                .Where(g => g.schoolid == grademark.schoolid && g.GradeId != Id)
                .FirstOrDefaultAsync(g => (grademark.PercentageFrom >= g.PercentageFrom && grademark.PercentageFrom <= g.PercentageUpto) ||
                                   (grademark.PercentageUpto >= g.PercentageFrom && grademark.PercentageUpto <= g.PercentageUpto) ||
                                   (grademark.PercentageFrom <= g.PercentageFrom && grademark.PercentageUpto >= g.PercentageUpto));

            if (overlappingGrade != null)
            {
                throw new InvalidOperationException($"Percentage range {grademark.PercentageFrom}-{grademark.PercentageUpto}% overlaps with existing grade '{overlappingGrade.GradeName}' ({overlappingGrade.PercentageFrom}-{overlappingGrade.PercentageUpto}%).");
            }

         

    // Validate percentage range
    if (grademark.PercentageFrom > grademark.PercentageUpto)
    {
        throw new InvalidOperationException("Percentage From cannot be greater than Percentage Upto.");
    }

    txtk.GradeName = grademark.GradeName;
    txtk.PercentageFrom = grademark.PercentageFrom;
    txtk.PercentageUpto = grademark.PercentageUpto;
    txtk.GradePoint = grademark.GradePoint;
    txtk.Description = grademark.Description;
    
    await _context.SaveChangesAsync();
    return txtk;

        }
        public async Task<GradeMark?> DeleteGradeMarkAsync(int id)
        {
            var cls = await _context.GradeMark.FirstOrDefaultAsync(c => c.GradeId == id);
            if (cls is null) return null;

            _context.GradeMark.Remove(cls);
            await _context.SaveChangesAsync();
            return cls;

        }
        public async Task<byte[]> GenerategrademarkExcelAsync(int schoolId)
        {
            var list = await _context.GradeMark.

                Where(s => s.schoolid == schoolId).Select(a => new exportgrademarkDTO
                {
                   gradename=a.GradeName,
                   PercentageFrom=a.PercentageFrom,
                   PercentageUpto=a.PercentageUpto,
                   GradePoint=a.GradePoint,
                   Description=a.Description,

                }).ToListAsync();

            return grademarkExcelHelper.ExportgrademarkExcel(list);
        }
        public static class grademarkExcelHelper
        {
            public static byte[] ExportgrademarkExcel(List<exportgrademarkDTO> List)
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Grademark Details");

                    // Add headers
                    worksheet.Cells[1, 1].Value = "S.No";
                    worksheet.Cells[1, 2].Value = "Grade";
                    worksheet.Cells[1, 3].Value = "Percentage From";
                    worksheet.Cells[1, 4].Value = "Percentage To";
                    worksheet.Cells[1, 5].Value = "Grade Point";
                    worksheet.Cells[1, 6].Value = "Description";






                    int row = 2;
                    int serial = 1;

                    foreach (var st in List)
                    {
                        worksheet.Cells[row, 1].Value = serial; // Serial number
                        worksheet.Cells[row, 2].Value = st.gradename;
                        worksheet.Cells[row, 3].Value = st.PercentageFrom;
                        worksheet.Cells[row, 4].Value = st.PercentageUpto;
                        worksheet.Cells[row, 5].Value = st.GradePoint;
                        worksheet.Cells[row, 6].Value = st.Description;


                        using (var headerRange = worksheet.Cells[1, 1, 1, 6]) // Row 1, Col 1 to Row 1, Col 3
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
