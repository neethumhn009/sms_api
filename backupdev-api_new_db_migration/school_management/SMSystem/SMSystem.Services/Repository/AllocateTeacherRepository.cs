using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AllocateTeacherDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Common.Exceptions;
using SMSystem.Services.Dtos.TeacherAllocation;
using SMSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Threading;
using SMSystem.Services.Common.Types;

namespace SMSystem.Services.Repository
{
    public class AllocateTeacherRepository : IAllocateTeacher
    {
        private readonly ApplicationDbContext _context;
        private readonly AcademicstageInterface _StageInterface;
        private readonly SubjectInterface _SubjectInterface;
        private readonly ITeacherRepository _teacherRepository;
        public AllocateTeacherRepository(ApplicationDbContext context, AcademicstageInterface stageInterface, SubjectInterface subjectInterface, ITeacherRepository teacherRepository)
        {
            _context = context;
            _StageInterface = stageInterface;
            _SubjectInterface = subjectInterface;
            _teacherRepository = teacherRepository;
        }
        public async Task<List<TeacherAllocation>> AllocateTeachersBulkAsync(AllocateTeacherBulkPOSTDto bulkDto, int schoolId)
        {
            var teacherAllocations = new List<TeacherAllocation>();

            foreach (var dto in bulkDto.Allocations)
            {
                var teacher = await _context.Users.FindAsync(dto.TeacherId);
                var @class = await _context.Classes.FindAsync(dto.ClassId);
                var division = await _context.Divisions.FindAsync(dto.DivisionId);
                var subject = await _context.Subject.FindAsync(dto.SubjectId);
                var school = await _context.Schools.FindAsync(schoolId);
                var academicYear = await _context.AcademicYear.FindAsync(dto.AcademicYearId);


                if (teacher == null) throw new Exception($"Teacher not found for ID {dto.TeacherId}");
                if (@class == null) throw new Exception($"Class not found for ID {dto.ClassId}");
                if (division == null) throw new Exception($"Division not found for ID {dto.DivisionId}");
                if (subject == null) throw new Exception($"Subject not found for ID {dto.SubjectId}");
                if (academicYear == null) throw new Exception($"Academic Year not found for ID {dto.AcademicYearId}");
                if (school == null) throw new Exception($"School not found for ID {schoolId}");

                // Check for duplicate allocation
                var exists = await _context.TeacherAllocations.AnyAsync(t =>
                    t.TeacherId == dto.TeacherId &&
                    t.ClassId == dto.ClassId &&
                    t.DivisionId == dto.DivisionId &&
                    t.SubjectId == dto.SubjectId &&
                    t.SchoolId == schoolId &&
                    t.AcademicYearId == dto.AcademicYearId
                    
                );

                if (exists)
                {
                    var teacherFullName = $"{teacher.FirstName} {(string.IsNullOrWhiteSpace(teacher.MiddleName) ? "" : teacher.MiddleName + " ")}{teacher.LastName}".Trim();

                    throw new KeyNotFoundException(
                        $"This subject is already assigned to the selected teacher "
                    );
                }
                teacherAllocations.Add(new TeacherAllocation
                {
                    TeacherId = dto.TeacherId,
                    ClassId = dto.ClassId,
                    DivisionId = dto.DivisionId,
                    SubjectId = dto.SubjectId,
                    SchoolId = schoolId,
                    AcademicYearId = dto.AcademicYearId
                });
                
            }

            _context.TeacherAllocations.AddRange(teacherAllocations);
            await _context.SaveChangesAsync();

            return teacherAllocations;
        }



        public async Task<List<AllocateTeacherGETDto>> GetAllTeacherAllocationsAsync(int schoolId, int? academicYearId)
        {
            var query = _context.TeacherAllocations
                .Include(ta => ta.Teacher)
                .Include(ta => ta.Class)
                    .ThenInclude(c => c.Divisions)
                    .Include(ta => ta.Class)
        .ThenInclude(c => c.Academicclasses)
            .ThenInclude(ac => ac.AcademicsStage)
                .Where(t => t.SchoolId == schoolId);

            if (academicYearId.HasValue)
                query = query.Where(t => t.AcademicYearId == academicYearId.Value);

            var allocations = await query
                .GroupBy(t => new
                {
                    t.AllocationId,
                    t.TeacherId,
                    t.Teacher.FirstName,
                    t.Teacher.MiddleName,
                    t.Teacher.LastName,
                    t.AcademicYearId,
                    t.SchoolId
                })
                .Select(g => new AllocateTeacherGETDto
                {
                    AllocationId = g.First().AllocationId,
                    TeacherId = g.Key.TeacherId,
                    TeacherFirstName = g.Key.FirstName,
                    TeacherMiddleName = g.Key.MiddleName,
                    TeacherLastName = g.Key.LastName,
                    AcademicYearId = g.Key.AcademicYearId,
                    SchoolId = g.Key.SchoolId,
                    Allocations = g
                        .GroupBy(a => new { a.ClassId, ClassName = a.Class.Name, a.DivisionId, DivisionName = a.Division.Name,
                            AcademicStageId = a.Class.Academicclasses
                             .Select(ac => ac.AcademicsStage.Id)
                             .FirstOrDefault(),
                            AcademicStageName = a.Class.Academicclasses
                               .Select(ac => ac.AcademicsStage.levelName)
                               .FirstOrDefault()
                        })
                        .Select(classGroup => new AllocationClassDto
                        {
                            ClassId = classGroup.Key.ClassId,
                            ClassName = classGroup.Key.ClassName,
                            DivisionId = classGroup.Key.DivisionId,
                            DivisionName = classGroup.Key.DivisionName,
                            AcademicStageId = classGroup.Key.AcademicStageId,
                            AcademicStageName = classGroup.Key.AcademicStageName,
                            Subjects = classGroup.Select(sub => new AllocationSubjectDto
                            {
                                SubjectId = sub.SubjectId,
                                SubjectName = sub.Subject.Name,
                                subjecttype=sub.Subject.SubjectType.ToString(),
                            }).ToList()
                        }).ToList()
                })
                .ToListAsync();

            var queryList = await query.ToListAsync();
            foreach (var allocation in allocations)
            {
                allocation.Allocations.ForEach(a =>
                {
                    var selectedAllocation = queryList.First(q => q.AllocationId == allocation.AllocationId);
                    a.RequiredPeriodsPerWeek = selectedAllocation.RequiredPeriodsPerWeek;
                    a.IsActive = selectedAllocation.IsActive;
                    a.IsUnpaid = selectedAllocation.IsUnpaid;
                });
            }
            return allocations;
        }

        // Flat format variant of allocations without nesting
        public async Task<List<SubjectTeacherAllocationFlatViewDto>> GetAllTeacherAllocationsFlatAsync(int schoolId, int? academicYearId)
        {
            var query = _context.TeacherAllocations
                .Include(ta => ta.Teacher)
                .Include(ta => ta.Class)
                    .ThenInclude(c => c.Academicclasses)
                        .ThenInclude(ac => ac.AcademicsStage)
                .Include(ta => ta.Division)
                .Include(ta => ta.Subject)
                .Where(t => t.SchoolId == schoolId);

            if (academicYearId.HasValue)
                query = query.Where(t => t.AcademicYearId == academicYearId.Value);

            var result = await query
                .Select(t => new SubjectTeacherAllocationFlatViewDto()
                {
                    AllocationId = t.AllocationId,
                    TeacherId = t.TeacherId,
                    TeacherFirstName = t.Teacher.FirstName,
                    TeacherMiddleName = t.Teacher.MiddleName,
                    TeacherLastName = t.Teacher.LastName,
                    AcademicYearId = t.AcademicYearId,
                    SchoolId = t.SchoolId,
                    ClassId = t.ClassId,
                    ClassName = t.Class.Name,
                    DivisionId = t.DivisionId,
                    DivisionName = t.Division.Name,
                    AcademicStageId = t.Class.Academicclasses
                        .Select(ac => ac.AcademicsStage.Id)
                        .FirstOrDefault(),
                    AcademicStageName = t.Class.Academicclasses
                        .Select(ac => ac.AcademicsStage.levelName)
                        .FirstOrDefault(),
                    SubjectId = t.SubjectId,
                    SubjectName = t.Subject.Name,
                    SubjectTypeName = t.Subject.SubjectType.ToString(),
                    RequiredPeriodsPerWeek = t.RequiredPeriodsPerWeek,
                    IsActive = t.IsActive,
                    IsUnpaid = t.IsUnpaid
                })
                .ToListAsync();

            return result;
        }

        public async Task<List<AllocateTeacherGETDto>> GetTeacherAllocationsAsync(string teacherId, int schoolId, int? academicYearId)
        {
            var teacher = await _context.Users.FindAsync(teacherId);
            if (teacher == null)
                throw new Exception("Teacher details not found.");

            var query = _context.TeacherAllocations
                .Include(ta => ta.Teacher)
                .Include(ta => ta.Class)
                    .ThenInclude(c => c.Divisions)
                .Where(t => t.SchoolId == schoolId && t.TeacherId == teacherId);

            if (academicYearId.HasValue)
                query = query.Where(t => t.AcademicYearId == academicYearId.Value);

            var allocations = await query
                .GroupBy(t => new
                {
                    t.AllocationId,
                    t.TeacherId,
                    t.Teacher.FirstName,
                    t.Teacher.MiddleName,
                    t.Teacher.LastName,
                    t.AcademicYearId,
                    t.SchoolId
                })
                .Select(g => new AllocateTeacherGETDto
                {
                    AllocationId = g.First().AllocationId,
                    TeacherId = g.Key.TeacherId,
                    TeacherFirstName = g.Key.FirstName,
                    TeacherMiddleName = g.Key.MiddleName,
                    TeacherLastName = g.Key.LastName,
                    AcademicYearId = g.Key.AcademicYearId,
                    SchoolId = g.Key.SchoolId,
                    Allocations = g
                        .GroupBy(a => new { a.ClassId, ClassName = a.Class.Name, a.DivisionId, DivisionName = a.Division.Name })
                        .Select(classGroup => new AllocationClassDto
                        {
                            ClassId = classGroup.Key.ClassId,
                            ClassName = classGroup.Key.ClassName,
                            DivisionId = classGroup.Key.DivisionId,
                            DivisionName = classGroup.Key.DivisionName,
                            Subjects = classGroup.Select(sub => new AllocationSubjectDto
                            {
                                SubjectId = sub.SubjectId,
                                SubjectName = sub.Subject.Name
                            }).ToList()
                        }).ToList()
                })
                .ToListAsync();

            return allocations;
        }


        public async Task<TeacherAllocation> UpdateTeacherAllocationsAsync(AllocateTeacherPOSTDto allocateTeacherDto, int allocationId, int schoolId)
        {
            var allocation = await _context.TeacherAllocations.FindAsync(allocationId);

            if (allocation == null) throw new Exception("Allocation details not found");


            var entities = await _context.Schools
                .Where(s => s.Id == schoolId)
                .Select(s => new
                {
                    School = s,
                    Teacher = _context.Users.FirstOrDefault(t => t.Id == allocateTeacherDto.TeacherId),
                    AcademicYear = _context.AcademicYear.FirstOrDefault(a => a.AcademicYearId == allocateTeacherDto.AcademicYearId),
                    Class = _context.Classes.FirstOrDefault(c => c.ClassId == allocateTeacherDto.ClassId),
                    Division = _context.Divisions.FirstOrDefault(d => d.DivisionId == allocateTeacherDto.DivisionId),
                    Subject = _context.Subject.FirstOrDefault(sub => sub.SubjectId == allocateTeacherDto.SubjectId),
                    ExistingAllocation = _context.TeacherAllocations.FirstOrDefault(t =>
                        t.TeacherId == allocateTeacherDto.TeacherId &&
                        t.ClassId == allocateTeacherDto.ClassId &&
                        t.DivisionId == allocateTeacherDto.DivisionId &&
                        t.SubjectId == allocateTeacherDto.SubjectId)
                })
                .FirstOrDefaultAsync();

            // Validate fetched entities
            if (entities == null || entities.School == null)
                throw new Exception("School details not found.");
            if (entities == null || entities.AcademicYear == null)
                throw new Exception("Academic Year details not found.");
            if (entities.Teacher == null)
                throw new Exception("Teacher details not found.");
            if (entities.Class == null)
                throw new Exception("Class details not found.");
            if (entities.Division == null)
                throw new Exception("Division details not found.");
            if (entities.Subject == null)
                throw new Exception("Subject details not found.");
            // if (entities.ExistingAllocation != null)
            //     throw new AlreadyAssignedExistsException("The teacher is already allocated to this class, division, and subject.");

            allocation.TeacherId = allocateTeacherDto.TeacherId;
            allocation.SubjectId = allocateTeacherDto.SubjectId;
            allocation.ClassId = allocateTeacherDto.ClassId;
            allocation.DivisionId = allocateTeacherDto.DivisionId;
            allocation.AcademicYearId = allocateTeacherDto.AcademicYearId;
            allocation.RequiredPeriodsPerWeek = allocateTeacherDto.RequiredPeriodsPerWeek;
            
            if(allocateTeacherDto.IsActive.HasValue)
                allocation.IsActive = allocateTeacherDto.IsActive.Value;
            
            if(allocateTeacherDto.IsUnpaid.HasValue)
                allocation.IsUnpaid = allocateTeacherDto.IsUnpaid.Value;

            await _context.SaveChangesAsync();

            return allocation;

        }
        public async Task<List<TeacherClassSubjectDTO>> GetTeacherAllocationsWithClassTeacherFlagAsync(string teacherId,int academicyearId)
        {
            // Step 1: Get subject allocations for this teacher
            var allocations = await _context.TeacherAllocations
                .Include(t => t.Class)
                .Include(t => t.Division)
                .Include(t => t.Subject)
                .Where(t => t.TeacherId == teacherId && t.AcademicYearId == academicyearId)
                .ToListAsync();

            // Step 2: Get all class teacher assignments for this teacher
            var classTeacherAssigns = await _context.Assignteachers
                .Include(ct => ct.Class)
                .Include(ct => ct.division)
                .Where(ct => ct.teacher_id == teacherId)
                .ToListAsync();

            var result = new List<TeacherClassSubjectDTO>();

            // Step 3: Add all subject allocations first
            foreach (var allocation in allocations)
            {
                bool isClassTeacher = classTeacherAssigns
                    .Any(ct => ct.class_id == allocation.ClassId && ct.div_id == allocation.DivisionId);

                result.Add(new TeacherClassSubjectDTO
                {
                    ClassId = allocation.ClassId,
                    ClassName = allocation.Class?.Name,
                    DivisionId = allocation.DivisionId,
                    DivisionName = allocation.Division?.Name,
                    SubjectId = allocation.SubjectId,
                    SubjectName = allocation.Subject?.Name,
                    SubjectTypeName = allocation.Subject?.SubjectType.ToString(),
                    IsClassTeacher = isClassTeacher
                });
            }

            // Step 4: Add class teacher classes that are NOT already in allocations
            var existingPairs = result
                .Select(r => new { r.ClassId, r.DivisionId })
                .ToHashSet();

            var missingClassTeacherClasses = classTeacherAssigns
                .Where(ct => !existingPairs.Any(x => x.ClassId == ct.class_id && x.DivisionId == ct.div_id))
                .Select(ct => new TeacherClassSubjectDTO
                {
                    ClassId = ct.class_id,
                    ClassName = ct.Class?.Name,
                    DivisionId = ct.div_id,
                    DivisionName = ct.division?.Name,
                    
                    SubjectName = null,
                    SubjectTypeName = null,
                    IsClassTeacher = true
                })
                .ToList();

            // Step 5: Combine both
            result.AddRange(missingClassTeacherClasses);

            // Step 6 (Optional): Ensure absolute uniqueness (defensive check)
            result = result
                .GroupBy(r => new { r.ClassId, r.DivisionId, r.SubjectId })
                .Select(g => g.First())
                .ToList();

            return result;
        }
        public async Task<TeacherAllocationCountDTO> GetTeacherAllocationCountAsync(string teacherId, int academicyearId)
        {
            var allocations = _context.TeacherAllocations.Where(t => t.TeacherId == teacherId && t.AcademicYearId == academicyearId);
            var classcount = await allocations.Select(a => new { a.ClassId, a.DivisionId }).Distinct().CountAsync();
            var subjectcount = await allocations.Select(a => new { a.SubjectId }).Distinct().CountAsync();
            return new TeacherAllocationCountDTO
            {
                NumberOfClasses = classcount,
                NumberOfSubjects = subjectcount,

            };
        }
        public async Task<HomeworkCountDTO> GetActiveHomeworkCountAsync(string teacherId, int academicYearId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var count = await _context.Homework
                .Where(h => h.TeacherId == teacherId
                         && h.academicyearId == academicYearId
                         && h.DueDate >= today)
                .CountAsync();

            return new HomeworkCountDTO { ActiveHomeworkCount = count };
        }
        public async Task<List<TeacherClassSubjectStudentCountDTO>> GetTeacherClassSubjectStudentCountAsync(string teacherId, int academicYearId)
        {

            // Step 1: Get all teacher allocations for that academic year
            var allocations = await _context.TeacherAllocations
                .Include(ta => ta.Class)
                .Include(ta => ta.Division)
                .Include(ta => ta.Subject)
                .Where(ta => ta.TeacherId == teacherId && ta.AcademicYearId == academicYearId)
                .ToListAsync();

            // Step 2: Get all class/div pairs where teacher is class teacher
            var assignedClassTeacherPairs = await _context.Assignteachers
                .Include(at => at.Class)
                .Include(at => at.division)
                .Where(at => at.teacher_id == teacherId)
                .Select(at => new { at.class_id, ClassName = at.Class.Name, at.div_id, DivisionName = at.division.Name })
                .ToListAsync();

            var result = new List<TeacherClassSubjectStudentCountDTO>();

            // Step 3: Handle all class/div from subject allocations
            foreach (var allocation in allocations)
            {
                var studentCount = await _context.Students
                    .Where(s =>
                        s.ClassId == allocation.ClassId &&
                        s.DivisionId == allocation.DivisionId &&
                        s.AcademicYearId == academicYearId&&!s.IsDeleted)
                    .CountAsync();

                bool isClassTeacher = assignedClassTeacherPairs
                    .Any(at => at.class_id == allocation.ClassId && at.div_id == allocation.DivisionId);

                result.Add(new TeacherClassSubjectStudentCountDTO
                {
                    ClassId = allocation.ClassId,
                    ClassName = allocation.Class?.Name,
                    DivisionId = allocation.DivisionId,
                    DivisionName = allocation.Division?.Name,
                    SubjectId = allocation.SubjectId,
                    SubjectName = allocation.Subject?.Name,
                    SubjectTypeName = allocation.Subject?.SubjectType.ToString(),
                    StudentCount = studentCount,
                    IsClassTeacher = isClassTeacher
                });
            }

            // Step 4: Add only class teacher classes that are NOT already in subject allocations
            var existingClassDivPairs = result
                .Select(r => new { r.ClassId, r.DivisionId })
                .ToHashSet();

            foreach (var pair in assignedClassTeacherPairs)
            {
                bool alreadyExists = existingClassDivPairs
                    .Any(x => x.ClassId == pair.class_id && x.DivisionId == pair.div_id);

                if (!alreadyExists)
                {
                    var studentCount = await _context.Students
                        .Where(s =>
                            s.ClassId == pair.class_id &&
                            s.DivisionId == pair.div_id &&
                            s.AcademicYearId == academicYearId)
                        .CountAsync();

                    result.Add(new TeacherClassSubjectStudentCountDTO
                    {
                        ClassId = pair.class_id,
                        ClassName = pair.ClassName,
                        DivisionId = pair.div_id,
                        DivisionName = pair.DivisionName,
                        
                        SubjectName = null,
                        SubjectTypeName = null,
                        StudentCount = studentCount,
                        IsClassTeacher = true
                    });
                }
            }

            // Step 5: Optional — remove any accidental duplicates (defensive check)
            result = result
                .GroupBy(r => new { r.ClassId, r.DivisionId, r.SubjectId })
                .Select(g => g.First())
                .ToList();

            return result;
        }

        public async Task<List<TeacherClassStudentCountDTO>> GetTeacherClassStudentCountAsync(string teacherId, int academicYearId)
        {
            // Step 1: Get all allocations for this teacher
            var allocations = await _context.TeacherAllocations
                .Include(ta => ta.Class)
                .Include(ta => ta.Division)
                .Include(ta=>ta.Subject)
                .Where(ta => ta.TeacherId == teacherId && ta.AcademicYearId == academicYearId)
                .ToListAsync();

            // Step 2: Get all class/div pairs where the teacher is a class teacher
            var assignedClassTeacherPairs = await _context.Assignteachers
                .Where(at => at.teacher_id == teacherId)
                .Select(at => new { at.class_id, at.div_id })
                .ToListAsync();

            // Step 3: Group by Class + Division so duplicates are removed
            var classDivGroups = allocations
                .GroupBy(a => new { a.ClassId, a.Class.Name, a.DivisionId, DivisionName = a.Division.Name });

            var result = new List<TeacherClassStudentCountDTO>();

            foreach (var group in classDivGroups)
            {
                var studentCount = await _context.Students
                    .Where(s =>
                        s.ClassId == group.Key.ClassId &&
                        s.DivisionId == group.Key.DivisionId &&
                        s.AcademicYearId == academicYearId&&!s.IsDeleted==true)
                    .CountAsync();

                bool isClassTeacher = assignedClassTeacherPairs
                    .Any(at => at.class_id == group.Key.ClassId && at.div_id == group.Key.DivisionId);

                //  subjects for this class/division
                var subjects = group
                    .Select(g => new SubjectteacherDTO
                    {
                        SubjectId = g.Subject.SubjectId,
                        SubjectName = g.Subject.Name,
                        SubjectTypeId = g.Subject.SubjectType.HasValue ? (int)g.Subject.SubjectType.Value : 0,
                        SubjectTypeName = g.Subject.SubjectType.HasValue ? g.Subject.SubjectType.Value.ToString():null
                    })
                    .Distinct()
                    .ToList();


                result.Add(new TeacherClassStudentCountDTO
                {
                    ClassId = group.Key.ClassId,
                    ClassName = group.Key.Name,
                    DivisionId = group.Key.DivisionId,
                    DivisionName = group.Key.DivisionName,
                    StudentCount = studentCount,
                    IsClassTeacher = isClassTeacher,
                    Subjects=subjects
                });
            }

            return result;
        }

        public async Task<TeacherAllocationImportResult> ImportTeacherAllocationsAsync(IFormFile file, int schoolId, int academicYearId)
        {
            var result = new TeacherAllocationImportResult();

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);

            var ws = workbook.Worksheet("TeacherAllocation");
            if (ws == null)
            {
                result.Errors.Add("TeacherAllocation sheet not found in template");
                return result;

            }
            var allocations = new List<AllocateTeacherPOSTDto>();

            foreach (var row in ws.RowsUsed().Skip(1))
            {
                try
                {
                    string stageName = row.Cell(1).GetString().Trim();
                    string className = row.Cell(2).GetString().Trim();
                    string divisionName = row.Cell(3).GetString().Trim();
                    string subjectName = row.Cell(4).GetString().Trim();
                    string teacherName = row.Cell(5).GetString().Trim();

                    if (string.IsNullOrWhiteSpace(stageName) ||
                        string.IsNullOrWhiteSpace(className) ||
                        string.IsNullOrWhiteSpace(divisionName) ||
                        string.IsNullOrWhiteSpace(subjectName) ||
                        string.IsNullOrWhiteSpace(teacherName))
                    {
                        result.Errors.Add($"Row {row.RowNumber()}: Missing required fields.");
                        continue;
                    }
                    // 📌 1. Academic Stage
                    var stage = await _context.AcademicsStage
                        .FirstOrDefaultAsync(s => s.levelName == stageName && s.schoolId == schoolId);

                    if (stage == null)
                        throw new Exception($"Invalid Academic Stage '{stageName}' in row {row.RowNumber()}");

                    // 📌 2. Class
                    var cls = await _context.Classes
                        .FirstOrDefaultAsync(c => c.Name == className && c.SchoolId == schoolId);

                    if (cls == null)
                        throw new Exception($"Invalid Class '{className}' in row {row.RowNumber()}");

                    // 📌 3. Division
                    var division = await _context.Divisions
                        .FirstOrDefaultAsync(d => d.Name == divisionName && d.ClassId == cls.ClassId);

                    if (division == null)
                        throw new Exception($"Invalid Division '{divisionName}' in row {row.RowNumber()}");

                    // 📌 4. Subject (stage + subject name match)
                    var subject = await _context.Subject
                        .FirstOrDefaultAsync(s => s.Name == subjectName &&
                                                  s.academicstageId == stage.Id &&
                                                  s.SchoolId == schoolId);

                    if (subject == null)
                        throw new Exception($"Invalid Subject '{subjectName}' for Stage '{stageName}' in row {row.RowNumber()}");

                    // 📌 5. Teacher full name
                    var teacher = await (
                        from user in _context.Users
                        join userRole in _context.UserRoles on user.Id equals userRole.UserId
                        join role in _context.Roles on userRole.RoleId equals role.Id
                        where role.NormalizedName == "TEACHER_ACADEMIC_ADMIN"
                              && user.Status == UserStatus.Active
                              && !user.IsDeleted
                              && ((user.FirstName + " " + user.LastName).Trim()) == teacherName.Trim()
                        select user
                    ).FirstOrDefaultAsync();

                    if (teacher == null)
                        throw new Exception($"Invalid Teacher '{teacherName}' in row {row.RowNumber()}");

                    // 📌 Add to list
                    allocations.Add(new AllocateTeacherPOSTDto
                    {
                        TeacherId = teacher.Id,
                        ClassId = cls.ClassId,
                        DivisionId = division.DivisionId,
                        SubjectId = subject.SubjectId,
                        AcademicYearId = academicYearId
                    });
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Row {row.RowNumber()}: {ex.Message}");
                }
            }
            // Save valid records
            if (allocations.Count > 0)
            {
                try
                {
                    await AllocateTeachersBulkAsync(
                    new AllocateTeacherBulkPOSTDto { Allocations = allocations },
                    schoolId);

                    result.SuccessCount = allocations.Count;
                }


                catch (KeyNotFoundException ex)
                {
                    // Duplicate allocation found
                    result.Errors.Add(ex.Message);
                }
                catch (Exception ex)
                {
                    // Other errors
                    result.Errors.Add($"Failed to save allocations: {ex.Message}");
                }
            }
            return result;
        }

        public async Task<byte[]> GenerateTeacherAllocationTemplateAsync(int schoolId)
        {
            // --------------- FETCH DATA ---------------
            var stages = await _StageInterface.GetAllStagesWithClassesAsync(schoolId);

            var classesByStage = new Dictionary<string, List<string>>();
            var divisionsByClass = new Dictionary<string, List<string>>();
            var subjectsByStage = new Dictionary<string, List<string>>();
            var teachersByStageSubject = new Dictionary<string, Dictionary<string, List<string>>>();

            foreach (var stage in stages)
            {
                classesByStage[stage.StageName] = stage.Classes.Select(c => c.ClassName).ToList();

                var subjects = await _SubjectInterface.GetSubjectsByAcademicStageIdAsync(stage.StageId);
                subjectsByStage[stage.StageName] = subjects.Select(s => s.Name).ToList();

                teachersByStageSubject[stage.StageName] = new Dictionary<string, List<string>>();
                foreach (var sub in subjects)
                {
                    var teacherResp = await _teacherRepository.GetTeachersByStageAndSubjectAsync(
                        new TeacherFilterRequest { AcademicStageId = stage.StageId, SubjectId = sub.SubjectId },
                        CancellationToken.None);

                    teachersByStageSubject[stage.StageName][sub.Name] =
                        (teacherResp?.Data ?? new List<TeacherListResponseDto>()).Select(t => t.FullName).ToList();
                }

                foreach (var cls in stage.Classes)
                {
                    var divs = await _context.Divisions
                        .Where(d => d.ClassId == cls.ClassId)
                        .Select(d => d.Name)
                        .ToListAsync();

                    divisionsByClass[cls.ClassName] = divs;
                }
            }

            // --------------- CREATE XLSX ---------------
            using var ms = new MemoryStream();
            using (SpreadsheetDocument document = SpreadsheetDocument.Create(ms, SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                // Styles
                var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylesPart.Stylesheet = CreateStyleSheet();
                stylesPart.Stylesheet.Save();

                // Create worksheet parts
                WorksheetPart dataPart = workbookPart.AddNewPart<WorksheetPart>();
                WorksheetPart mainPart = workbookPart.AddNewPart<WorksheetPart>();

                // ---------------- BUILD DATA SHEET ----------------
                SheetData dataSheetData = new SheetData();
                dataPart.Worksheet = new Worksheet(dataSheetData);

                // Column A: Stages
                uint row = 1;
                foreach (var stage in stages)
                {
                    AppendTextCellToSheet(dataSheetData, 1, row, stage.StageName);
                    row++;
                }
                int lastStageRow = (int)row - 1;

                var definedNames = new List<DefinedNameInfo>();

                // Stages named range (no quoting, sheet is named Data)
                if (lastStageRow >= 1)
                {
                    definedNames.Add(new DefinedNameInfo
                    {
                        Name = "Stages",
                        Reference = $"Data!$A$1:$A${lastStageRow}"
                    });
                }

                // Classes: one column per stage starting from B
                int classCol = 2;
                foreach (var stage in stages)
                {
                    var clsList = classesByStage.ContainsKey(stage.StageName) ? classesByStage[stage.StageName] : new List<string>();
                    int r = 1;
                    foreach (var c in clsList)
                    {
                        AppendTextCellToSheet(dataSheetData, classCol, (uint)r, c);
                        r++;
                    }
                    if (clsList.Any())
                    {
                        var safeStage = SafeRangeName(stage.StageName); // e.g. "1" -> "N1"
                        var name = $"Class_{safeStage}";
                        definedNames.Add(new DefinedNameInfo
                        {
                            Name = name,
                            Reference = $"Data!${GetExcelColumnName(classCol)}$1:${GetExcelColumnName(classCol)}${r - 1}"
                        });
                    }
                    classCol++;
                }

                // Divisions: each class gets its own column
                int divCol = classCol;
                var allClasses = stages.SelectMany(s => s.Classes).ToList();
                foreach (var cls in allClasses)
                {
                    var divs = divisionsByClass.ContainsKey(cls.ClassName) ? divisionsByClass[cls.ClassName] : new List<string>();
                    int rr = 1;
                    foreach (var d in divs)
                    {
                        AppendTextCellToSheet(dataSheetData, divCol, (uint)rr, d);
                        rr++;
                    }
                    if (divs.Any())
                    {
                        var safeClass = SafeRangeName(cls.ClassName);
                        var name = $"Division_{safeClass}";
                        definedNames.Add(new DefinedNameInfo
                        {
                            Name = name,
                            Reference = $"Data!${GetExcelColumnName(divCol)}$1:${GetExcelColumnName(divCol)}${rr - 1}"
                        });
                    }
                    divCol++;
                }

                // Subjects: one column per stage
                int subjCol = divCol;
                foreach (var stage in stages)
                {
                    var subs = subjectsByStage.ContainsKey(stage.StageName) ? subjectsByStage[stage.StageName] : new List<string>();
                    int r2 = 1;
                    foreach (var s in subs)
                    {
                        AppendTextCellToSheet(dataSheetData, subjCol, (uint)r2, s);
                        r2++;
                    }
                    if (subs.Any())
                    {
                        var safeStage = SafeRangeName(stage.StageName);
                        var name = $"Subject_{safeStage}";
                        definedNames.Add(new DefinedNameInfo
                        {
                            Name = name,
                            Reference = $"Data!${GetExcelColumnName(subjCol)}$1:${GetExcelColumnName(subjCol)}${r2 - 1}"
                        });
                    }
                    subjCol++;
                }

                // Teachers: a column per (stage,subject)
                int teachCol = subjCol;
                foreach (var stage in stages)
                {
                    var safeStage = SafeRangeName(stage.StageName);
                    var subs = subjectsByStage.ContainsKey(stage.StageName) ? subjectsByStage[stage.StageName] : new List<string>();
                    foreach (var sub in subs)
                    {
                        var teachers = teachersByStageSubject.ContainsKey(stage.StageName) &&
                                       teachersByStageSubject[stage.StageName].ContainsKey(sub)
                            ? teachersByStageSubject[stage.StageName][sub]
                            : new List<string>();

                        int tr = 1;
                        foreach (var t in teachers)
                        {
                            AppendTextCellToSheet(dataSheetData, teachCol, (uint)tr, t);
                            tr++;
                        }

                        if (teachers.Any())
                        {
                            var safeSub = SafeRangeName(sub);
                            var name = $"Teacher_{safeStage}_{safeSub}";
                            definedNames.Add(new DefinedNameInfo
                            {
                                Name = name,
                                Reference = $"Data!${GetExcelColumnName(teachCol)}$1:${GetExcelColumnName(teachCol)}${tr - 1}"
                            });
                        }

                        teachCol++;
                    }
                }

                dataPart.Worksheet.Save();

                // ---------------- CREATE SHEETS & DEFINEDNAMES ----------------
                // Append sheets first so references exist in workbook
                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

                Sheet mainSheet = new Sheet()
                {
                    Id = workbookPart.GetIdOfPart(mainPart),
                    SheetId = 1,
                    Name = "TeacherAllocation"
                };
                Sheet dataSheet = new Sheet()
                {
                    Id = workbookPart.GetIdOfPart(dataPart),
                    SheetId = 2,
                    Name = "Data"
                };
                sheets.Append(mainSheet);
                sheets.Append(dataSheet);

                // Add defined names AFTER sheets exist (use unquoted "Data!..." references)
                if (!workbookPart.Workbook.Elements<DefinedNames>().Any())
                    workbookPart.Workbook.AppendChild(new DefinedNames());

                var definedNamesContainer = workbookPart.Workbook.GetFirstChild<DefinedNames>();
                foreach (var dn in definedNames)
                {
                    // ensure name starts with letter (Excel-friendly). SafeRangeName already prefixes numbers,
                    // but this is extra guard
                    string name = dn.Name;
                    if (char.IsDigit(name[0])) name = "N" + name;

                    // Important: Use unquoted sheet name (Data!$A$1:$A$5). Avoid surrounding single quotes unless sheet has spaces.
                    var definedName = new DefinedName { Name = name, Text = dn.Reference };
                    definedNamesContainer.Append(definedName);
                }

                // ---------------- CREATE MAIN SHEET (headers + validations) ----------------
                SheetData mainSheetData = new SheetData();
                mainPart.Worksheet = new Worksheet(mainSheetData);

                // Header row
                Row headerRow = new Row { RowIndex = 1 };
                string[] headers = { "Academic Stage *", "Class *", "Division *", "Subject *", "Teacher *" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var headerCell = CreateRichTextHeaderCell(i + 1, 1, headers[i]);
                    headerRow.Append(headerCell);
                }
                mainSheetData.Append(headerRow);

                // -------------- DATA VALIDATIONS --------------
                // We must produce formulas that map the raw A2/D2 values into the same "safe" names we created.
                // We use an IF(ISNUMBER(--LEFT(...,1)) test to detect numeric first character and prefix 'N' if needed,
                // matching SafeRangeName which prefixes digits with 'N'.

                // Helper to produce safe reference expression string for a cell (e.g. A2 -> safe text)
                // For Excel formula: SUBSTITUTE(...) is used to replace spaces (not needed for single-word names, but harmless).
                // The expression below resolves to either "N" & SUBSTITUTE(A2," ","_") when first char is digit, else SUBSTITUTE(A2," ","_")
                string safeA2Expr = "IF(ISNUMBER(--LEFT($A2,1)),\"N\" & SUBSTITUTE($A2,\" \",\"_\"),SUBSTITUTE($A2,\" \",\"_\"))";
                string safeB2Expr = "IF(ISNUMBER(--LEFT($B2,1)),\"N\" & SUBSTITUTE($B2,\" \",\"_\"),SUBSTITUTE($B2,\" \",\"_\"))";
                string safeD2Expr = "IF(ISNUMBER(--LEFT($D2,1)),\"N\" & SUBSTITUTE($D2,\" \",\"_\"),SUBSTITUTE($D2,\" \",\"_\"))";

                var dvList = new List<DataValidation>();

                // A: Stage
                dvList.Add(CreateListDataValidation("A2:A200", "=Stages"));

                // B: Class -> Class_<safe A2>
                dvList.Add(CreateListDataValidation("B2:B200", $"=INDIRECT(\"Class_\" & {safeA2Expr})"));

                // C: Division -> Division_<safe B2>
                dvList.Add(CreateListDataValidation("C2:C200", $"=INDIRECT(\"Division_\" & {safeB2Expr})"));

                // D: Subject -> Subject_<safe A2>
                dvList.Add(CreateListDataValidation("D2:D200", $"=INDIRECT(\"Subject_\" & {safeA2Expr})"));

                // E: Teacher -> Teacher_<safe A2>_<safe D2>
                dvList.Add(CreateListDataValidation("E2:E200", $"=INDIRECT(\"Teacher_\" & {safeA2Expr} & \"_\" & {safeD2Expr})"));

                var dataValidations = new DataValidations();
                foreach (var dv in dvList) dataValidations.Append(dv);
                // IMPORTANT: set count attribute
                dataValidations.Count = (UInt32Value)(uint)dvList.Count;

                mainPart.Worksheet.AppendChild(dataValidations);
                mainPart.Worksheet.Save();

                workbookPart.Workbook.Save();
                // do NOT call document.Close(); using block disposes it
            }

            return ms.ToArray();
        }

        // -------------------- Helpers --------------------

        private class DefinedNameInfo
        {
            public string Name { get; set; }
            public string Reference { get; set; }
        }

        private void AppendTextCellToSheet(SheetData sheetData, int columnIndex, uint rowIndex, string text)
        {
            Row row = sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex == rowIndex);
            if (row == null)
            {
                row = new Row { RowIndex = rowIndex };
                sheetData.Append(row);
            }

            var cell = new Cell
            {
                CellReference = GetExcelColumnName(columnIndex) + rowIndex.ToString(),
                DataType = CellValues.InlineString
            };

            var inlineString = new InlineString();
            inlineString.Append(new Text(text ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve });
            cell.Append(inlineString);
            row.Append(cell);
        }

        private string SafeRangeName(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "N_EMPTY";
            var s = input.Trim();
            var allowed = new List<char>();
            foreach (var c in s)
            {
                if (char.IsLetterOrDigit(c) || c == '_') allowed.Add(c);
                else allowed.Add('_');
            }
            string outName = new string(allowed.ToArray());
            if (char.IsDigit(outName[0])) outName = "N" + outName;
            return outName;
        }

        private string GetExcelColumnName(int columnNumber)
        {
            int dividend = columnNumber;
            string columnName = String.Empty;
            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar('A' + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }

        private DataValidation CreateListDataValidation(string range, string formula)
        {
            var dv = new DataValidation
            {
                Type = DataValidationValues.List,
                AllowBlank = true,
                ShowInputMessage = true,
                ShowErrorMessage = true,
                SequenceOfReferences = new ListValue<StringValue>() { InnerText = range },
                Formula1 = new Formula1(formula)
            };
            return dv;
        }

        private Stylesheet CreateStyleSheet()
        {
            return new Stylesheet(
                new Fonts(
                    new Font(),                            // 0 default
                    new Font(new Bold()),                  // 1 bold
                    new Font(new Color() { Rgb = "FFFF0000" }) // 2 red
                ),
                new Fills(
                    new Fill(new PatternFill() { PatternType = PatternValues.None }), // 0
                    new Fill(new PatternFill() { PatternType = PatternValues.Gray125 }), // 1
                    new Fill(new PatternFill(new ForegroundColor { Rgb = "FFD9D9D9" }) { PatternType = PatternValues.Solid }) // 2 light gray
                ),
                new Borders(new Border()),
                new CellFormats(
                    new CellFormat(), // 0 default
                    new CellFormat() { FontId = 1, FillId = 2, BorderId = 0, ApplyFill = true } // 1 header style: bold + gray fill
                )
            );
        }

        private Cell CreateRichTextHeaderCell(int columnIndex, uint rowIndex, string text)
        {
            string cellRef = GetExcelColumnName(columnIndex) + rowIndex.ToString();

            var cell = new Cell
            {
                CellReference = cellRef,
                DataType = CellValues.InlineString,
                StyleIndex = 1 // header style
            };

            var inline = new InlineString();
            string normalText = text.Contains("*") ? text.Replace("*", "").TrimEnd() : text;

            var runNormal = new Run();
            runNormal.Append(new RunProperties()); // inherit style
            runNormal.Append(new Text(normalText) { Space = SpaceProcessingModeValues.Preserve });
            inline.Append(runNormal);

            if (text.Contains("*"))
            {
                var runStar = new Run();
                runStar.Append(new RunProperties(new Color() { Rgb = "FFFF0000" })); // red
                runStar.Append(new Text(" *") { Space = SpaceProcessingModeValues.Preserve });
                inline.Append(runStar);
            }

            cell.Append(inline);
            return cell;
        }

    }

}

