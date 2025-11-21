using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.ModelDTO.SubjectDTO;
using SMSystem.Entity.Models.Shared;
using OfficeOpenXml;
using SMSystem.Entity.ModelDTO.StreamDTO;
using SMSystem.Entity.ModelDTO.stageDTO;
using Microsoft.AspNetCore.Http;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Services.Mappers;

namespace SMSystem.Services.Repository
{
    public class SubjectRepository : SubjectInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public SubjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<object?> AssignSubjectToTeacherAsync(int subjectId, string teacherId)
        {
            var subject = await _context.Subject.FindAsync(subjectId);
            if (subject is null) throw new Exception("subject details not found");

            var teacher = await _context.Teacher.FindAsync(teacherId);
            if (teacher is null) throw new Exception("teacher details not found");

            var existingTeacherSubject = await _context.TeacherSubjects
                                                        .Where(ts => ts.TeacherId == teacherId && ts.subjectId == subjectId)
                                                        .FirstOrDefaultAsync();
            if (existingTeacherSubject is not null) throw new Exception("The teacher already has this subject");


            var newTeacherSubject = new TeacherSubject
            {
                TeacherId = teacherId,
                subjectId = subjectId
            };
            await _context.TeacherSubjects.AddAsync(newTeacherSubject);
            await _context.SaveChangesAsync();

            return newTeacherSubject;

        }

        public async Task<Subject> CreateSubjectAsync(Subject _subject, List<Createstream> streamList)
        {
            // Check if the subject with the same name already exists for the same school
            //var subjectExists = await _context.Subject
            //    .AnyAsync(c => c.Name == _subject.Name && c.SchoolId == _subject.SchoolId);

            //if (subjectExists)
            //{
            //    throw new KeyNotFoundException($"Subject '{_subject.Name}' already exists for this school.");
            //}

            // Always set PracticalName to null when creating a subject
            if (!string.IsNullOrWhiteSpace(_subject.Subjectcode))
            {
                bool codeExists = await _context.Subject
                    .AnyAsync(s => s.Subjectcode == _subject.Subjectcode && s.SchoolId == _subject.SchoolId);

                if (codeExists)
                {
                    throw new KeyNotFoundException($"Subject code '{_subject.Subjectcode}' already exists for this school.");
                }
            }


            if (_subject.academicstageId.HasValue)
            {
                bool academicStageExists = await _context.AcademicsStage
                    .AnyAsync(a => a.Id == _subject.academicstageId.Value);

                if (!academicStageExists)
                {
                    throw new KeyNotFoundException($"Academic stage with ID {_subject.academicstageId} does not exist.");
                }
            }
            // Validate department
            if (_subject.depId.HasValue)
            {
                bool departmentExists = await _context.Departments
                    .AnyAsync(d => d.Id == _subject.depId.Value);

                if (!departmentExists)
                {
                    throw new KeyNotFoundException($"Department with ID {_subject.depId} does not exist.");
                }
            }
            if (_subject.categorysubject == categorysubject.NonAcademics)
            {
                if (_subject.SubjectType.HasValue)
                {
                    throw new KeyNotFoundException("Subject type should not be selected for non-academic subjects.");
                }
            }
            else if (_subject.categorysubject == null)
            {
                if (!_subject.SubjectType.HasValue)
                {
                    throw new KeyNotFoundException("Subject type is required when category is not selected.");
                }
            }
            else
            {
                // For other categories, SubjectType is required
                if (!_subject.SubjectType.HasValue)
                {
                    throw new KeyNotFoundException("Subject type is required for this category of subject.");
                }
            }

            if (streamList != null && streamList.Any())
            {
                foreach (var stream in streamList)
                {
                    bool streamExists = await _context.streamschool
                        .AnyAsync(s => s.Id == stream.streamId);

                    if (!streamExists)
                    {
                        throw new KeyNotFoundException($"Stream with ID {stream.streamId} does not exist.");
                    }
                }
            }

            await _context.Subject.AddAsync(_subject);
            await _context.SaveChangesAsync();
            // Save related stream mappings
            if (streamList != null && streamList.Any())
            {
                foreach (var stream in streamList)
                {
                    var subjectStream = new Subjectstream
                    {
                        SubjectId = _subject.SubjectId,
                        streamId = stream.streamId
                    };
                    await _context.Subjectstream.AddAsync(subjectStream);
                }

                await _context.SaveChangesAsync(); // Save Subjectstream entries if any
            }

            return _subject;
        }

        public async Task<Subject?> DeleteSubjectAsync(int id)
        {
            var sub = await _context.Subject
                .Include(s => s.OtherReference)
                .Include(s => s.TeacherSubjects)
                .Include(s => s.classtimetables)
                .Include(s => s.examsubjects)
                .Include(s => s.Results)
                .Include(s => s.Homework)
                .Include(s => s.HomeworkCorrections)
                .Include(s => s.LiveClassTeacher)
                .Include(s=>s.Subjectstreams)
                .FirstOrDefaultAsync(c => c.SubjectId == id);

            if (sub is null) return null;

            // ✅ Check if the subject is referenced in TeacherAllocation or other critical tables
            var hasTeacherAllocations = await _context.TeacherAllocations
                .AnyAsync(ta => ta.SubjectId == id);

            var hasClassAndSubjects = await _context.ClassAndSubjects
                .AnyAsync(cs => cs.SubjectId == id);

            if (hasTeacherAllocations || hasClassAndSubjects)
            {
                throw new Exception("Unable to delete the subject because it is referenced in other records.");
            }

            // Check for other related data that prevents deletion
            var hasRelatedData = sub.OtherReference?.Any() == true ||
                               sub.TeacherSubjects?.Any() == true ||
                               sub.classtimetables?.Any() == true ||
                               sub.examsubjects?.Any() == true ||
                               sub.Results?.Any() == true ||
                               sub.Homework?.Any() == true ||
                               sub.HomeworkCorrections?.Any() == true ||
                               sub.LiveClassTeacher?.Any() == true ||
                               sub.Subjectstreams?.Any() == true;

            if (hasRelatedData)
            {
                throw new Exception("Unable to delete the subject because it is referenced in other records.");
            }

            // If no references exist, proceed with deletion
            _context.Subject.Remove(sub);
            await _context.SaveChangesAsync();
            return sub;
        }


        public async Task<List<Subject>> GetAllAsync(int schoolId)
        {

            return await _context.Subject.Include(s=>s.AcademicsStage).Include(s=>s.Department)
                .Include(s=>s.Subjectstreams).ThenInclude(ss => ss.StreamSchool).Where(c => c.SchoolId == schoolId).ToListAsync();


        }

        public async Task<Subject?> GetSubjectByIdAsync(int id)
        {
            var sub = await _context.Subject.Include(s => s.AcademicsStage).Include(s => s.Department)
                .Include(s => s.Subjectstreams).ThenInclude(ss => ss.StreamSchool).FirstOrDefaultAsync(c => c.SubjectId == id);

            if (sub == null) return null;

            return sub;

        }

        public async Task<Subject?> UpdateSubjectAsync(int id, UpdateSubjectDTO dto)
        {
            var sub = await _context.Subject
                .Include(s => s.AcademicsStage)
                .Include(s => s.Department)
                .Include(s => s.Subjectstreams)
                .FirstOrDefaultAsync(c => c.SubjectId == id);

            if (sub is null) return null;

            // Duplicate SubjectCode check (exclude same subject)
            bool codeExists = await _context.Subject
                .AnyAsync(s => s.Subjectcode == dto.SubjectCode && s.SubjectId != id);
            if (codeExists)
                throw new KeyNotFoundException($"Subject code '{dto.SubjectCode}' already exists.");

            //  Overwrite values before validation
            sub.Name = dto.Name;
            sub.SubjectType = dto.SubjectType;
            sub.categorysubject = dto.categorysubject;
            sub.Subjectcode = dto.SubjectCode;
            sub.academicstageId = dto.academicstageId;
            sub.depId = dto.departmentId;

            //  Validation runs on NEW values
            if (sub.categorysubject == categorysubject.NonAcademics)
            {
                if (sub.SubjectType.HasValue)
                    throw new KeyNotFoundException("Subject type should not be selected for non-academic subjects.");
                sub.SubjectType = null; // enforce null
            }
            else
            {
                if (!sub.SubjectType.HasValue)
                    throw new KeyNotFoundException("Subject type is required for this category of subject.");
            }

            // Update streams
            var existingStreams = _context.Subjectstream.Where(ss => ss.SubjectId == id);
            _context.Subjectstream.RemoveRange(existingStreams);

            if (dto.streamupdate != null && dto.streamupdate.Any())
            {
                foreach (var stream in dto.streamupdate)
                {
                    _context.Subjectstream.Add(new Subjectstream
                    {
                        SubjectId = id,
                        streamId = stream.streamId
                    });
                }
            }

            await _context.SaveChangesAsync();
            return sub;
        }
        public async Task<List<SubjectDTO>> GetSubjectsByAcademicStageIdAsync(int academicStageId)
        {
            return await _context.Subject
        .Where(s => s.academicstageId == academicStageId)
        .Select(s => new SubjectDTO
        {
            SubjectId = s.SubjectId,
            Name = s.Name,
            SubjectTypeValue = (int?)s.SubjectType,
            SubjectTypeName = s.SubjectType != null ? s.SubjectType.ToString() : null
        })
        .ToListAsync();
        }

        //public async Task<string> UpdatePracticalNameAsync(int subjectId, int schoolId, string practicalName)
        //{
        //    var subject = await _context.Subject
        //        .FirstOrDefaultAsync(s => s.SubjectId == subjectId && s.SchoolId == schoolId);

        //    if (subject == null)
        //        return "Subject not found for the provided SchoolId and SubjectId.";

        //    if (subject.SubjectType == 0)
        //        return "Cannot assign PracticalName. SubjectType is 0.";

        //    subject.PracticalName = practicalName;
        //    await _context.SaveChangesAsync();
        //    return "success";
        //}
        public async Task<byte[]> GeneratesubjectExcelAsync(int schoolId)
        {
            var sublist = await _context.Subject.Include(s => s.Subjectstreams).
                Include(a => a.AcademicsStage).Include(d => d.Department).
                Where(s => s.SchoolId == schoolId).Select(a => new exportsubjectDTO
                {
                    subjectcode = a.Subjectcode,
                    subjectname = a.Name,
                    subjecttype = a.SubjectType.ToString(),
                    subjectcategory = a.categorysubject.ToString(),
                    academicstage = a.AcademicsStage.levelName,
                    department = a.Department.DepartmentName,
                    stream = a.Subjectstreams.Select(sa => new getstream
                    {
                        streamname = sa.StreamSchool.streamName
                    }).ToList()


                }).ToListAsync();

            return subjectExcelHelper.ExportsubjectExcel(sublist);
        }

        public async Task<ExcelImportResultDto> UploadSubjectTemplateAsync(IFormFile file, int schoolId)
        {
            var result = new ExcelImportResultDto();

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            using var package = new ExcelPackage(stream);
            var ws = package.Workbook.Worksheets["Subject_Template"];
            if (ws == null)
                throw new Exception("Worksheet 'Subject_Template' not found.");

            int row = 2;
            while (ws.Cells[row, 1].Value != null || ws.Cells[row, 2].Value != null)
            {
                try
                {
                    string subjectCode = ws.Cells[row, 1].GetValue<string>()?.Trim();
                    string subjectName = ws.Cells[row, 2].GetValue<string>()?.Trim();
                    string subjectType = ws.Cells[row, 3].GetValue<string>()?.Trim();
                    string subjectCategory = ws.Cells[row, 4].GetValue<string>()?.Trim();
                    string academicStage = ws.Cells[row, 5].GetValue<string>()?.Trim();
                    string department = ws.Cells[row, 6].GetValue<string>()?.Trim();
                    string streamName = ws.Cells[row, 7].GetValue<string>()?.Trim();

                    // Required field validation
                    if (string.IsNullOrEmpty(subjectCode) || string.IsNullOrEmpty(subjectName) || string.IsNullOrEmpty(academicStage))
                        throw new Exception($"Subject Code, Subject Name, and Academic Stage are required at row {row}");

                    // Optional Enums: Only parse if value present
                    SubjectTypeEnum? subjectTypeEnum = null;
                    if (!string.IsNullOrWhiteSpace(subjectType))
                    {
                        if (!Enum.TryParse(subjectType, true, out SubjectTypeEnum parsedType))
                            throw new Exception($"Invalid Subject Type '{subjectType}'");
                        subjectTypeEnum = parsedType;
                    }

                    categorysubject? categoryEnum = null;
                    if (!string.IsNullOrWhiteSpace(subjectCategory))
                    {
                        if (!Enum.TryParse(subjectCategory, true, out categorysubject parsedCategory))
                            throw new Exception($"Invalid Category '{subjectCategory}'");
                        categoryEnum = parsedCategory;
                    }


                    var academicStageId = await _context.AcademicsStage
                        .Where(a => a.levelName == academicStage && a.schoolId == schoolId)
                        .Select(a => a.Id).FirstOrDefaultAsync();

                    if (academicStageId == 0)
                        throw new Exception($"Academic Stage '{academicStage}' not found");

                    int? departmentId = null;
                    if (!string.IsNullOrWhiteSpace(department))
                    {
                        departmentId = await _context.Departments
                            .Where(d => d.DepartmentName == department && d.schoolId == schoolId)
                            .Select(d => d.Id)
                            .FirstOrDefaultAsync();

                        if (departmentId == 0)
                            throw new Exception($"Department '{department}' not found");
                    }

                    List<int> streamIds = new();
                    if (!string.IsNullOrWhiteSpace(streamName))
                    {
                        streamIds = await _context.streamschool
                            .Where(s => s.streamName == streamName && s.schoolId == schoolId)
                            .Select(s => s.Id)
                            .ToListAsync();
                    }


                    var createDto = new CreateSubjectDTO
                    {
                        SchoolId = schoolId,
                        Name = subjectName,
                        SubjectCode = subjectCode,
                        academicstageId = academicStageId,
                        departmentId = departmentId,
                        SubjectType = subjectTypeEnum,
                        categorysubject = categoryEnum ?? default,
                        streamadd = streamIds.Select(id => new Createstream { streamId = id }).ToList()
                    };

                    var subject = createDto.ToCreateSubjectDTO();
                    await CreateSubjectAsync(subject, createDto.streamadd);

                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    result.FailedCount++;
                    result.Errors.Add($"Row {row}: {ex.Message}");
                }

                row++;
            }

            return result;
        }

        public static class subjectExcelHelper
        {
            public static byte[] ExportsubjectExcel(List<exportsubjectDTO> subList)
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Subject Details");

                    // Add headers
                    worksheet.Cells[1, 1].Value = "S.No";
                    worksheet.Cells[1, 2].Value = "Subject Code";
                    worksheet.Cells[1, 3].Value = "Subject Name";
                    worksheet.Cells[1, 4].Value = "Subject Type";
                    worksheet.Cells[1, 5].Value = "Subject Category";
                    worksheet.Cells[1, 6].Value = "Academic Stage";
                    worksheet.Cells[1, 7].Value = "Department";
                    worksheet.Cells[1, 8].Value = "Stream";

                    int row = 2;
                    int serial = 1;

                    foreach (var st in subList)
                    {
                        worksheet.Cells[row, 1].Value = serial; // Serial number
                        worksheet.Cells[row, 2].Value = st.subjectcode;
                        worksheet.Cells[row, 3].Value = st.subjectname;
                        worksheet.Cells[row, 4].Value = st.subjecttype;
                        worksheet.Cells[row, 5].Value = st.subjectcategory;
                        worksheet.Cells[row, 6].Value = st.academicstage;
                        worksheet.Cells[row, 7].Value = st.department;
                        
                        worksheet.Cells[row, 8].Value = string.Join(" , ", st.stream.Select(a =>
                           $"{a.streamname}"));
                        using (var headerRange = worksheet.Cells[1, 1, 1, 8]) // Row 1, Col 1 to Row 1, Col 3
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
