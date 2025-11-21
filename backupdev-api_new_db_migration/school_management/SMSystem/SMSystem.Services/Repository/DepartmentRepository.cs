
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;
using SMSystem.Entity.ModelDTO.DepartmentDTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using OfficeOpenXml;
using SMSystem.Entity.ModelDTO.stageDTO;
//using SMSystem.Entity.Migrations;

namespace SMSystem.Services.Repository
{
    public class DepartmentRepository : Idepartment
    {
        private readonly ApplicationDbContext _context;



        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Department> AddDepartmentAsync(CreateDTO dto)
        {     // Check if department with the same name already exists for the school
            var existingDepartment = await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentName.ToLower() == dto.DepartmentName.ToLower()
                                       && d.schoolId == dto.schoolId);

            if (existingDepartment != null)
            {
                throw new KeyNotFoundException($" {dto.DepartmentName} already exists for this school.");
            }
            var existingDepId = await _context.Departments
               .FirstOrDefaultAsync(d => d.departmentId.ToLower() == dto.depId.ToLower()
                                      && d.schoolId == dto.schoolId);

            if (existingDepId != null)
            {
                throw new KeyNotFoundException($" {dto.depId} already exists for this school.");
            }
            var department = new Department
            { departmentId=dto.depId,
                DepartmentName = dto.DepartmentName,
                schoolId = dto.schoolId
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return department;
        }
        public async Task<IEnumerable<GetDto>> GetDepartmentsBySchoolIdAsync(int schoolId)
        {
            return await _context.Departments
                .Where(d => d.schoolId == schoolId)
                .Select(d => new GetDto
                {
                    DepartmentId = d.Id,
                    depId=d.departmentId,
                    DepartmentName = d.DepartmentName,
                    SchoolId = d.schoolId
                })
                .ToListAsync();
        }
        public async Task<GetDto> GetDepartmentbyId(int Id)
        {
            return await _context.Departments
       .Where(d => d.Id == Id)
       .Select(d => new GetDto
       {
           DepartmentId = d.Id,
           depId = d.departmentId,
           DepartmentName = d.DepartmentName,
           SchoolId = d.schoolId
       })
       .FirstOrDefaultAsync();
        }
        public async Task<GetDto> UpdatedepartmentAsync(int schoolId, int departmentId, UpdateDepartmentNameDTO dto)
        {
            var dep = await _context.Departments
                .Include(e => e.School)
                .FirstOrDefaultAsync(d => d.Id == departmentId);
            if (dep == null) 
                throw new KeyNotFoundException($"DepartmentID {departmentId} not found.");

            // Validate related entities
            var school = await _context.Schools.FindAsync(schoolId);
            if (school == null)
                throw new KeyNotFoundException("Invalid SchoolId");
            if (dep.schoolId != schoolId)
                throw new KeyNotFoundException("The department does not belong to the specified school.");
            bool isDuplicate = await _context.Departments.AnyAsync(d =>
                    d.schoolId == schoolId &&
                    d.Id != departmentId &&
                    (d.DepartmentName.ToLower() == dto.DepartmentName.ToLower() || d.departmentId == dto.depId));

            if (isDuplicate)
                throw new KeyNotFoundException("A department with the same name or department ID already exists for the school.");
            // Update name
            dep.DepartmentName = dto.DepartmentName;
            dep.departmentId = dto.depId;
            await _context.SaveChangesAsync();

            // Map and return DTO
            return new GetDto
            {
                DepartmentId = dep.Id,
                depId=dep.departmentId,
                DepartmentName = dep.DepartmentName,
                SchoolId = dep.schoolId
            };
        }
        public async Task<bool> DeleteDepartmentAsync(int departmentId)
        {
            var department = await _context.Departments.FindAsync(departmentId);

            if (department == null)
                return false;

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<byte[]> GenerateDepartmentExcelAsync(int schoolId)
        {
            var deplist = await _context.Departments.
                Where(s => s.schoolId == schoolId).Select(a => new exportdeptDTO
                {
                    DepartmentCode = a.departmentId,
                    DepartmentName = a.DepartmentName,
                   
                }).ToListAsync();

            return depExcelHelper.ExportdepExcel(deplist);
        }
        public static class depExcelHelper
        {
            public static byte[] ExportdepExcel(List<exportdeptDTO> depList)
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Department Details");

                    // Add headers
                    worksheet.Cells[1, 1].Value = "S.No";
                    worksheet.Cells[1, 2].Value = "Department Code";
                    worksheet.Cells[1, 3].Value = "Department Name";
                   


                    int row = 2;
                    int serial = 1;

                    foreach (var dep in depList)
                    {
                        worksheet.Cells[row, 1].Value = serial; // Serial number
                        worksheet.Cells[row, 2].Value = dep.DepartmentCode;
                        worksheet.Cells[row, 3].Value = dep.DepartmentName;
                        using (var headerRange = worksheet.Cells[1, 1, 1, 3]) // Row 1, Col 1 to Row 1, Col 3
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
