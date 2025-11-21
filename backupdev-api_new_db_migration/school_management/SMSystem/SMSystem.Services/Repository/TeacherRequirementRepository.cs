using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Common.Types;
using SMSystem.Services.Dtos.TeacherRequirement;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository;

public class TeacherRequirementRepository(ApplicationDbContext db): ITeacherRequirementRepository
{
    public async Task<Result<TeacherRequirementFlatViewDto[]>> GetAllAsync(int academicYearId)
    {
        // Check if the academic year exists.
        var academicYearExists  = await db.AcademicYear
            .AnyAsync(a => a.AcademicYearId == academicYearId);
        if(!academicYearExists)
            return Result<TeacherRequirementFlatViewDto[]>.FromNotFoundError("Academic year does not exist");

        var res = await db.TeacherRequirements
            .Include(t=>t.Division)
            .Include(t => t.AcademicYear)
            .Include(t => t.AcademicsStage)
            .Include(t => t.Class)
            .Include(t => t.Subject)
            // .Include(t => t.Teacher)
            .Where(t => t.AcademicYearId == academicYearId)
            .ToListAsync();
        var data = res.Select(t => new TeacherRequirementFlatViewDto()
        {
            Id = t.Id,
            AcademicYearId = t.AcademicYearId,
            AcademicYearName = t.AcademicYear.Description,
            AcademicStageId = t.AcademicStageId,
            AcademicStageName = t.AcademicsStage.levelName,
            TeacherId = t.TeacherId,
            // TeacherName = $"{t.Teacher.FirstName} {t.Teacher.MiddleName} {t.Teacher.LastName}",
            ClassId = t.ClassId,
            ClassName = t.Class.Name,
            DivisionId = t.DivisionId,
            DivisionName = t.Division.Name,
            IsActive = t.IsActive,
            RequiredPeriodsPerWeek = t.RequiredPeriodsPerWeek,
            SubjectId = t.SubjectId,
            SubjectName = t.Subject.Name,
        }).ToArray();

        return new Result<TeacherRequirementFlatViewDto[]>(data);
    }

    public async Task<Result<TeacherRequirementFlatViewDto?>> GetByIdAsync(int id)
    {
        var requirement = await db.TeacherRequirements
            .Include(tr => tr.AcademicYear)
            .Include(tr => tr.AcademicsStage)
            .Include(tr => tr.Class)
            .Include(tr => tr.Division)
            .Include(tr => tr.Subject)
            .Include(tr => tr.Teacher)
            .FirstOrDefaultAsync(tr => tr.Id == id);

        if (requirement is null)
            return Result<TeacherRequirementFlatViewDto?>.FromNotFoundError("The record was not found");

        var dto = new TeacherRequirementFlatViewDto
        {
            Id = requirement.Id,
            AcademicYearId = requirement.AcademicYearId,
            AcademicYearName = requirement.AcademicYear?.Description,
            AcademicStageId = requirement.AcademicStageId,
            AcademicStageName = requirement.AcademicsStage?.levelName,
            TeacherId = requirement.TeacherId,
            TeacherName = $"{requirement.Teacher?.FirstName} {requirement.Teacher?.MiddleName} {requirement.Teacher?.LastName}".Trim(),
            ClassId = requirement.ClassId,
            ClassName = requirement.Class?.Name,
            DivisionId = requirement.DivisionId,
            DivisionName = requirement.Division?.Name,
            IsActive = requirement.IsActive,
            RequiredPeriodsPerWeek = requirement.RequiredPeriodsPerWeek,
            SubjectId = requirement.SubjectId,
            SubjectName = requirement.Subject?.Name,
        };

        return new Result<TeacherRequirementFlatViewDto?>(dto);
    }

    public async Task<Result<int>> CreateAsync(TeacherRequirementCreateDto dto)
    {
        if (dto == null)
            return Result<int>.FromNotFoundError("Teacher requirement create DTO is null");

        // Validate foreign keys exist
        var academicYearExists = await db.AcademicYear.AnyAsync(a => a.AcademicYearId == dto.AcademicYearId);
        if (!academicYearExists)
            return Result<int>.FromNotFoundError("Academic year does not exist");

        var subjectExists = await db.Subject.AnyAsync(s => s.SubjectId == dto.SubjectId);
        if (!subjectExists)
            return Result<int>.FromNotFoundError("Subject does not exist");

        var teacherExists = await db.Users.AnyAsync(t => t.Id == dto.TeacherId);
        if (!teacherExists)
            return Result<int>.FromNotFoundError("Teacher does not exist");

        var classExists = await db.Classes.AnyAsync(c => c.ClassId == dto.ClassId);
        if (!classExists)
            return Result<int>.FromNotFoundError("Class does not exist");

        var divisionExists = await db.Divisions.AnyAsync(d => d.DivisionId == dto.DivisionId);
        if (!divisionExists)
            return Result<int>.FromNotFoundError("Division does not exist");

        // Basic validation
        if (dto.RequiredPeriodsPerWeek < 0)
            return Result<int>.FromNotFoundError("Required periods per week must be non-negative");

        var academicStage = await db.AcademicsStage.FirstOrDefaultAsync(a => a.Id == dto.AcademicStageId);
        if (academicStage == null)
            return Result<int>.FromNotFoundError("Academic stage does not exist");

        var schoolId = academicStage.schoolId;

        if(schoolId == null)
            return Result<int>.FromNotFoundError("School does not exist");

        var requirement = new TeacherRequirement()
        {
            AcademicYearId = dto.AcademicYearId,
            AcademicStageId = dto.AcademicStageId,
            SubjectId = dto.SubjectId,
            TeacherId = dto.TeacherId,
            ClassId = dto.ClassId,
            DivisionId = dto.DivisionId,
            RequiredPeriodsPerWeek = dto.RequiredPeriodsPerWeek,
            IsActive = dto.IsActive,
            SchoolId = (int)schoolId
        };

        db.TeacherRequirements.Add(requirement);
        await db.SaveChangesAsync();

        return new Result<int>(requirement.Id);
    }

    // TODO: Stricter validations should be implemented later.
    public async Task<Result<bool>> UpdateAsync(int id, TeacherRequirementCreateDto dto)
    {
        if (dto == null)
            return Result<bool>.FromNotFoundError("Teacher requirement DTO is null");

        // Assumes dto contains an Id property identifying the record to update
        var requirement = await db.TeacherRequirements
            .FirstOrDefaultAsync(t => t.Id == id);

        if (requirement is null)
            return Result<bool>.FromNotFoundError("The record was not found");

        // Validate foreign keys exist
        var academicYearExists = await db.AcademicYear.AnyAsync(a => a.AcademicYearId == dto.AcademicYearId);
        if (!academicYearExists)
            return Result<bool>.FromNotFoundError("Academic year does not exist");

        var academicStageExists = await db.AcademicsStage.AnyAsync(a => a.Id == dto.AcademicStageId);
        if (!academicStageExists)
            return Result<bool>.FromNotFoundError("Academic stage does not exist");

        var subjectExists = await db.Subject.AnyAsync(s => s.SubjectId == dto.SubjectId);
        if (!subjectExists)
            return Result<bool>.FromNotFoundError("Subject does not exist");

        var teacherExists = await db.Users.AnyAsync(t => t.Id == dto.TeacherId);
        if (!teacherExists)
            return Result<bool>.FromNotFoundError("Teacher does not exist");

        var classExists = await db.Classes.AnyAsync(c => c.ClassId == dto.ClassId);
        if (!classExists)
            return Result<bool>.FromNotFoundError("Class does not exist");

        var divisionExists = await db.Divisions.AnyAsync(d => d.DivisionId == dto.DivisionId);
        if (!divisionExists)
            return Result<bool>.FromNotFoundError("Division does not exist");

        // Basic validation
        if (dto.RequiredPeriodsPerWeek < 0)
            return Result<bool>.FromNotFoundError("Required periods per week must be non-negative");

        // Update fields
        requirement.AcademicYearId = dto.AcademicYearId;
        requirement.AcademicStageId = dto.AcademicStageId;
        requirement.SubjectId = dto.SubjectId;
        requirement.TeacherId = dto.TeacherId;
        requirement.ClassId = dto.ClassId;
        requirement.DivisionId = dto.DivisionId;
        requirement.RequiredPeriodsPerWeek = dto.RequiredPeriodsPerWeek;
        requirement.IsActive = dto.IsActive;

        db.TeacherRequirements.Update(requirement);
        await db.SaveChangesAsync();

        return Result<bool>.FromSuccess(true);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var requirement = await db.TeacherRequirements
            .FirstOrDefaultAsync(t => t.Id == id);

        if(requirement is null)
            return Result<bool>.FromNotFoundError("The record was not found");

        db.Remove(requirement);
        await db.SaveChangesAsync();
        return Result<bool>.FromSuccess(true);
    }
}