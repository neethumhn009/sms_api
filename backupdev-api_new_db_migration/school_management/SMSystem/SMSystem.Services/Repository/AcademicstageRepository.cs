using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StaffDTO;
using SMSystem.Entity.ModelDTO.stageDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using static SMSystem.Services.Repository.StaffRepository;

namespace SMSystem.Services.Repository
{
   public  class AcademicstageRepository:AcademicstageInterface
    {
        private readonly ApplicationDbContext _context;

        public AcademicstageRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<StageResponseDTO> AddStageWithClassesAsync(CreatestageDTO dto)
        {
            var existingstage = await _context.AcademicsStage
                .FirstOrDefaultAsync(d => d.levelName.ToLower() == dto.stageName.ToLower()
                                       && d.schoolId == dto.schoolId);

            if (existingstage != null)
            {
                throw new KeyNotFoundException($" {dto.stageName} already exists for this school.");
            }
            var existingstageId = await _context.AcademicsStage
               .FirstOrDefaultAsync(d => d.levelId.ToLower() == dto.stageId.ToLower()
                                      && d.schoolId == dto.schoolId);

            if (existingstageId != null)
            {
                throw new KeyNotFoundException($" {dto.stageId} StageId already exists for this school.");
            }
            var classIds = dto.stageclasses.Select(sc => sc.classId).ToList();

            var conflictingClasses = await _context.Academicclasses
    .Include(ac => ac.AcademicsStage)
    .Include(ac => ac.classes) //Load the class details too
    .Where(ac => classIds.Contains(ac.classId) && ac.AcademicsStage.schoolId == dto.schoolId)
    .ToListAsync();

            if (conflictingClasses.Any())
            {
                var conflictMessages = conflictingClasses
                    .Select(c => $"Class '{c.classes.Name}' is already assigned to stage '{c.AcademicsStage.levelName}'")
                    .ToList();

                throw new KeyNotFoundException(string.Join("; ", conflictMessages));
            }
            // Create and save stage
            var stage = new AcademicsStage
            {   schoolId=dto.schoolId,
                levelId = dto.stageId,
                levelName = dto.stageName
            };

            await _context.AcademicsStage.AddAsync(stage);
            await _context.SaveChangesAsync();

            // Add academic classes
            foreach (var item in dto.stageclasses)
            {
                var academicClass = new Academicclass
                {
                    levelId = stage.Id,
                    classId = item.classId
                };
                _context.Academicclasses.Add(academicClass);
            }

            await _context.SaveChangesAsync();

            // Prepare response
            var result = new StageResponseDTO
            {   schoolId=dto.schoolId,
                stageCode = dto.stageId,
                stageName = dto.stageName,
                stageclasses = await _context.Academicclasses.Include(ac => ac.classes)
                    .Where(ac => ac.levelId == stage.Id)
                  
                    .Select(ac => new StageClassDTO
                    {
                        classId = ac.classId,
                        className = ac.classes.Name
                    })
                    .ToListAsync()
            };

            return result;
        }
        public async Task<List<GetStageDTO>> GetAllStagesWithClassesAsync(int schoolId)
        {
            var stages = await _context.AcademicsStage
      .Include(s => s.Academicclasses)
          .ThenInclude(ac => ac.classes)
      .Where(a => a.schoolId == schoolId)
      .ToListAsync();

            var result = stages.Select(stage =>
            {
                var classList = stage.Academicclasses
                    .Select(ac => new ClassDTO
                    {
                        ClassId = ac.classId,
                        ClassName = ac.classes.Name
                    })
                    .ToList();

                // Map classes to order value and retain original name
                var classOrderList = classList
                    .Select(c => new
                    {
                        Name = c.ClassName,
                        OrderValue = GetClassOrderValue(c.ClassName)
                    })
                    .OrderBy(c => c.OrderValue)
                    .ToList();

                string classRange = classOrderList.Count == 1
     ? classOrderList.First().Name
     : $"{classOrderList.First().Name} to {classOrderList.Last().Name}";

                return new GetStageDTO
                {
                    StageId = stage.Id,
                    Stagecode = stage.levelId,
                    StageName = stage.levelName,
                    ClassesCount = classList.Count,
                    ClassesRange = classRange,
                    Classes = classList
                };
            }).ToList();

            return result;
        }
        public async Task<StageResponseDTO> GetStageResponsebyId(int Id)
        {
            var stage = await _context.AcademicsStage
                .Include(s => s.Academicclasses)
                .ThenInclude(ac => ac.classes)
                .Where(s => s.Id == Id)
                .Select(stage => new StageResponseDTO
                {
                    stageCode = stage.levelId,
                  
                    stageName = stage.levelName,
                    
                    stageclasses = stage.Academicclasses.Select(ac => new StageClassDTO
                    {
                        classId = ac.classId,
                        className = ac.classes.Name
                    }).ToList()
                })
                .FirstOrDefaultAsync(); // You need FirstOrDefaultAsync, not ToListAsync

            return stage;
        }

        public async Task<bool> DeleteStageAsync(int stageId)
        {
            var stage = await _context.AcademicsStage
                .Include(s => s.Academicclasses)
                .FirstOrDefaultAsync(s => s.Id == stageId);

            if (stage == null)
                return false;

            // Remove related AcademicClasses if they exist
            if (stage.Academicclasses != null && stage.Academicclasses.Any())
            {
                _context.Academicclasses.RemoveRange(stage.Academicclasses);
            }

            _context.AcademicsStage.Remove(stage);

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<StageResponseDTO> UpdateStageAsync(int schoolId, int Id, UpdateStageDTO dto)
        {
            var stage = await _context.AcademicsStage
                .Include(s => s.Academicclasses)
                .FirstOrDefaultAsync(s => s.schoolId == schoolId && s.Id==Id);

            if (stage == null)
                throw new KeyNotFoundException("Stage not found.");

            // Duplicate check (excluding current stage)
            var duplicate = await _context.AcademicsStage.FirstOrDefaultAsync(s =>
                s.schoolId == schoolId &&
                s.Id != stage.Id &&
                (s.levelName.ToLower() == dto.stagename.ToLower() || s.levelId.ToLower() == dto.stageId.ToLower())
            );

            if (duplicate != null)
                throw new KeyNotFoundException($" {dto.stagename} already exists for this school.");
            var duplicateCode = await _context.AcademicsStage.FirstOrDefaultAsync(s =>
    s.schoolId == schoolId &&
    s.Id != stage.Id &&
    s.levelId.ToLower() == dto.stageId.ToLower()
);

            if (duplicateCode != null)
                throw new KeyNotFoundException($" {dto.stageId} already exists for this school.");

            //  Check if any of the classes in dto are already assigned to other stages
            var classIdsToUpdate = dto.stageclasses.Select(c => c.classId).ToList();

            var conflictingClasses = await _context.Academicclasses
     .Where(sc => classIdsToUpdate.Contains(sc.classId) && sc.levelId != stage.Id)
     .Include(sc => sc.classes)
     .Include(sc => sc.AcademicsStage)
     .ToListAsync();

            if (conflictingClasses.Any())
            {
                var conflictList = conflictingClasses
                    .Select(c =>
                        $"Class '{c.classes?.Name ?? "Unknown"}' is already assigned to stage '{c.AcademicsStage?.levelName ?? "Unknown"}'")
                    .ToList();

                throw new KeyNotFoundException(string.Join(", ", conflictList));
            }
            // Update basic properties
            stage.levelName = dto.stagename;
            stage.levelId = dto.stageId;

            // Get existing class IDs
            var existingClassIds = stage.Academicclasses.Select(ac => ac.classId).ToList();
            var newClassIds = dto.stageclasses.Select(c => c.classId).ToList();

            // Identify removed classes
            var toRemove = stage.Academicclasses.Where(ac => !newClassIds.Contains(ac.classId)).ToList();
            _context.Academicclasses.RemoveRange(toRemove);

            // Identify and add new classes
            var toAdd = newClassIds
                .Where(id => !existingClassIds.Contains(id))
                .Select(id => new Academicclass
                {
                    classId = id,
                    levelId = stage.Id
                }).ToList();

            await _context.Academicclasses.AddRangeAsync(toAdd);

            // Save all changes
            await _context.SaveChangesAsync();

            // Re-fetch stage with class details
            var updatedStage = await _context.AcademicsStage
                .Include(s => s.Academicclasses)
                    .ThenInclude(sc => sc.classes)
                .FirstOrDefaultAsync(s => s.Id == stage.Id);

            return new StageResponseDTO
            {
                schoolId = updatedStage.schoolId,
                stageCode = updatedStage.levelId,
                stageName = updatedStage.levelName,
                stageclasses = updatedStage.Academicclasses.Select(sc => new StageClassDTO
                {
                    classId = sc.classId,
                    className = sc.classes.Name
                }).ToList()
            };
        }
        private double GetClassOrderValue(string className)
        {
            className = className.Trim().ToLower();

            if (className.Contains("prekg")) return 0;
            if (className.Contains("lkg")) return 0.5;
            if (className.Contains("ukg")) return 0.75;

            var match = System.Text.RegularExpressions.Regex.Match(className, @"\d+");
            if (match.Success && double.TryParse(match.Value, out double number))
                return number;

            return 999; // Unknown class names go to end
        }
        public async Task<byte[]> GenerateAcademicstageExcelAsync(int schoolId)
        {
            var stagelist = await _context.AcademicsStage.Include(a => a.Academicclasses)
                .ThenInclude(a => a.classes).
                Where(s => s.schoolId == schoolId).Select(a => new exportstageDTO
                {
                    AcademicstageCode = a.levelId,
                    AcademicstageName=a.levelName,
                    Classes=a.Academicclasses.Select(sa => new ExportClassDTO
                    {
                        ClassName=sa.classes.Name
                    }).ToList()
                }).ToListAsync();

            return stageExcelHelper.ExportExcel(stagelist);
        }
        public static class stageExcelHelper
        {
            public static byte[] ExportExcel(List<exportstageDTO> stageList)
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Staff Details");

                    // Add headers
                    worksheet.Cells[1, 1].Value = "S.No";
                    worksheet.Cells[1, 2].Value = "AcademicStage Code";
                    worksheet.Cells[1, 3].Value = "Academicstage Name";
                    worksheet.Cells[1, 4].Value = "Classes";
                  

                    int row = 2;
                    int serial = 1;

                    foreach (var stage in stageList)
                    {
                        worksheet.Cells[row, 1].Value = serial; // Serial number
                        worksheet.Cells[row, 2].Value = stage.AcademicstageCode;
                        worksheet.Cells[row, 3].Value = stage.AcademicstageName;
                       
                        worksheet.Cells[row, 4].Value = string.Join(" , ", stage.Classes.Select(a =>
                            $"{a.ClassName}"));
                        using (var headerRange = worksheet.Cells[1, 1, 1, 4]) // Row 1, Col 1 to Row 1, Col 3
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

        public async Task<byte[]> GenerateStageImportTemplateAsync(int schoolId)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("AcademicStageImportTemplate");
            var requiredFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "Academicstage Code", "Academicstage Name", "Classes"
};

            var headers = new List<string>
{
    "Academicstage Code", "Academicstage Name", "Classes"
};



            for (int i = 0; i < headers.Count; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Style.Font.Bold = true;

                if (requiredFields.Contains(headers[i]))
                {
                    cell.RichText.Add(headers[i]);
                    var redStar = cell.RichText.Add(" *");
                    redStar.Color = Color.Red;
                }
                else
                {
                    cell.Value = headers[i];
                }

                worksheet.Column(i + 1).AutoFit();
            }



            int startRow = 2;
            int endRow = 100;
            var classList = await _context.Classes
                         .Where(d => d.SchoolId == schoolId)
                         .Select(d => d.Name)
                         .Distinct()
                         .ToListAsync();
            var lookupstageSheet = package.Workbook.Worksheets.Add("Lookupclass");
            for (int i = 0; i < classList.Count; i++)
            {
                lookupstageSheet.Cells[i + 1, 1].Value = classList[i];
            }

            var hiddenSheet = package.Workbook.Worksheets.Add("Lookups");
            for (int i = 0; i < classList.Count; i++)
            {
                hiddenSheet.Cells[i + 1, 1].Value = classList[i];
            }

            var classRange = hiddenSheet.Cells[1, 1, classList.Count, 1];
            var namedRange = package.Workbook.Names.Add("ClassList", classRange);
            namedRange.Worksheet.Hidden = eWorkSheetHidden.Hidden;

            // Apply dropdown to Classes column (C)
            var classValidation = worksheet.DataValidations.AddListValidation($"C{startRow}:C{endRow}");
            classValidation.Formula.ExcelFormula = "ClassList";

            return await Task.FromResult(package.GetAsByteArray());

        }



    }
}


