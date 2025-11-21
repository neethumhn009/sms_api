using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AcademicStageDto;
using SMSystem.Entity.ModelDTO.SubjectDTO;
using SMSystem.Entity.ModelDTO.TimeTableMasterSubjectCombinationDto;
using SMSystem.Entity.Models;
using SMSystem.Services.Common.Types;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository;

public class TimeTableSubjectCombinationRepository : ITimeTableSubjectCombinationRepository
{
    private readonly ApplicationDbContext _db;

    public TimeTableSubjectCombinationRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<TimeTableMasterSubjectCombinationViewDto[]?>> GetAllAsync(int academicYearId, string userId)
    {
        // Check if the user has permission to access this
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return Result<TimeTableMasterSubjectCombinationViewDto[]?>.FromPermissionDeniedError();
        
        var subjectCombinations = await _db.TimetableMasterSubjectCombinations
            .Include(m=>m.Classes)
            .ThenInclude(m=>m.Class)
            .Include(m=>m.Classes)
            .ThenInclude(m=>m.Division)
            .Include(m=>m.AcademicsStage)
            .Where(s => s.SchoolId == user.SchoolId && s.AcademicYearId == academicYearId)
            .Select(s => new TimeTableMasterSubjectCombinationViewDto
            {
                Id = s.Id,
                Subject1Id = s.Subject1Id,
                Subject2Id = s.Subject2Id,
                Subject1 = new GetSubjectDTO()
                {
                    SchoolId = s.SchoolId,
                    SubjectId = s.Subject1Id,
                    Name = s.Subject1.Name,
                },
                Subject2 = new GetSubjectDTO()
                {
                    SchoolId = s.SchoolId,
                    SubjectId = s.Subject2Id,
                    Name = s.Subject2.Name,
                },
                AcademicStage = new AcademicStageViewDto()
                {
                    Id = s.AcademicsStageId,
                    LevelId = s.AcademicsStage.levelId,
                    LevelName = s.AcademicsStage.levelName
                },
                Classes = s.Classes.Select(c=>new TimeTableMasterSubjectCombinationClassViewDto
                {
                    ClassId = c.ClassId,
                    ClassName = c.Class.Name,
                    DivisionId = c.DivisionId,
                    DivisionName = c.Division != null ? c.Division.Name : null,
                }).ToArray()
            }).ToArrayAsync();
        
        return new Result<TimeTableMasterSubjectCombinationViewDto[]?>(subjectCombinations);
    }

    public async Task<Result<TimeTableMasterSubjectCombinationViewDto?>> GetByIdAsync(int id, string userId)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return Result<TimeTableMasterSubjectCombinationViewDto?>.FromPermissionDeniedError();
        
        var subjectCombination = await _db.TimetableMasterSubjectCombinations
            .Include(m=>m.Classes)
            .ThenInclude(m=>m.Class)
            .Include(m=>m.Classes)
            .ThenInclude(m=>m.Division)
            .Include(s=>s.AcademicsStage)
            .Where(s => s.SchoolId == user.SchoolId && s.Id == id)
            .Select(s => new TimeTableMasterSubjectCombinationViewDto
            {
                Id = s.Id,
                Subject1Id = s.Subject1Id,
                Subject2Id = s.Subject2Id,
                Subject1 = new GetSubjectDTO()
                {
                    SchoolId = s.SchoolId,
                    SubjectId = s.Subject1Id,
                    Name = s.Subject1.Name,
                },
                Subject2 = new GetSubjectDTO()
                {
                    SchoolId = s.SchoolId,
                    SubjectId = s.Subject2Id,
                    Name = s.Subject2.Name,
                },
                AcademicStage = new AcademicStageViewDto()
                {
                    Id = s.AcademicsStageId,
                    LevelId = s.AcademicsStage.levelId,
                    LevelName = s.AcademicsStage.levelName
                },
                Classes = s.Classes.Select(c=>new TimeTableMasterSubjectCombinationClassViewDto
                {
                    ClassId = c.ClassId,
                    ClassName = c.Class.Name,
                    DivisionId = c.DivisionId,
                    DivisionName = c.Division != null ? c.Division.Name : null,
                }).ToArray()
            }).FirstOrDefaultAsync(t => t.Id == id);
        
        if(subjectCombination is null)
            return Result<TimeTableMasterSubjectCombinationViewDto?>.FromNotFoundError();
        
        return new Result<TimeTableMasterSubjectCombinationViewDto?>(subjectCombination);
    }

    public async Task<Result<int>> CreateAsync(TimeTableMasterSubjectCombinationCreateDto dto, string userId, CancellationToken cancellationToken = default)
    {
        int[] subjects = [dto.Subject1Id, dto.Subject2Id];
        
        // Check if both subjects are same.
        if(subjects.Distinct().Count() == 1)
            return Result<int>.FromValidationError(["Both subjects are same"]);
        
        var user = await _db.Users.FirstOrDefaultAsync(u=>u.Id == userId, cancellationToken);
        if (user is null)
            return Result<int>.FromPermissionDeniedError();

        var subjectsFromDb = await _db.Subject
            .Where(s => s.SchoolId == user.SchoolId)
            .Where(s => subjects.Contains(s.SubjectId))
            .ToListAsync(cancellationToken);
        
        if(subjectsFromDb.Count != 2)
            return Result<int>.FromValidationError(["Invalid subjects"]);
        
        // Check if the combination does not exist.
        var subjectCombinationsExists = await _db.TimetableMasterSubjectCombinations
            .AnyAsync(m=>m.Subject1Id == dto.Subject1Id && m.Subject2Id == dto.Subject2Id, cancellationToken);
        
        if(subjectCombinationsExists)
            return Result<int>.FromValidationError(["The given subject combination already exists"]);
        
        // Validating classes and divisions.
        var dtoClassIds = dto.Classes.Select(c => c.ClassId).Distinct();
        var classes = await _db.Classes
            .Include(c => c.Divisions)
            .Where(c=>dtoClassIds.Contains(c.ClassId))
            .Where(c => c.SchoolId == user.SchoolId)
            .ToListAsync(cancellationToken);

        if (dtoClassIds.Count() != classes.DistinctBy(c=>c.ClassId).Count())
            return Result<int>.FromValidationError(["Invalid classes"]);
        
        // Validating class divisions.
        var dtoDivisionIds = dto.Classes.Select(c => c.DivisionId);
        foreach (var @class in classes)
        {
            var classFromDto = dto.Classes.FirstOrDefault(c => c.ClassId == @class.ClassId);
            if(classFromDto is null)
                continue;
            
            if(classFromDto.DivisionId is null)
                continue;

            if (classFromDto.DivisionId != null && @class.Divisions == null)
                return Result<int>.FromValidationError(["Invalid divisions"]);

            if (!@class.Divisions.Any(c=>c.DivisionId == classFromDto.DivisionId))
                return Result<int>.FromValidationError(["Invalid divisions"]);
        }
        
        // Validating academic stage.
        var academicStageExists = await _db.AcademicsStage
            .AnyAsync(s => s.schoolId == user.SchoolId && s.Id == dto.AcademicStageId, cancellationToken);
        
        if(!academicStageExists)
            return Result<int>.FromValidationError(["Invalid academic stage"]);
        
        // Validating subject belongs to the academic stage.
        if(!subjectsFromDb.TrueForAll(s => s.academicstageId == dto.AcademicStageId))
            return Result<int>.FromValidationError(["Invalid subjects"]);

        // using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var subjectCombination = new TimetableMasterSubjectCombination()
        {
            SchoolId = user.SchoolId,
            Subject1Id = dto.Subject1Id,
            Subject2Id = dto.Subject2Id,
            AcademicsStageId = dto.AcademicStageId,
            AcademicYearId = dto.AcademicYearId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        subjectCombination.Classes = [];
        foreach (var @class in dto.Classes)
        {
            subjectCombination.Classes.Add(new TimeTableMasterSubjectCombinationClass()
            {
                ClassId = @class.ClassId,
                DivisionId = @class.DivisionId,
            });
        }

        await _db.TimetableMasterSubjectCombinations.AddRangeAsync(subjectCombination);
        await _db.SaveChangesAsync(cancellationToken);
        // transaction.CommitAsync(cancellationToken);
        return new Result<int>(subjectCombination.Id);
    }
    
    public async Task<Result<bool>> UpdateAsync(int id, TimeTableMasterSubjectCombinationCreateDto dto, string userId, CancellationToken cancellationToken = default)
    {
        // Get user along with the school id.
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if(user is null)
            return Result<bool>.FromPermissionDeniedError("Invalid user");
        
        // Check if the record trying to edit exists.
        var subjectCombinationExists = await _db.TimetableMasterSubjectCombinations
            .AnyAsync(s=>s.Id == id, cancellationToken);
        
        if(!subjectCombinationExists)
            return Result<bool>.FromNotFoundError("The given subject combination is not found");
        
        // Check if the subjects can be added by the current user.
        var subjectsCount = await _db.Subject
            .Where(s => s.SchoolId == user.SchoolId)
            .Where(s => new int[] { dto.Subject1Id, dto.Subject2Id }.Contains(s.SubjectId))
            .CountAsync(cancellationToken);
        
        if(subjectsCount != 2)
            return Result<bool>.FromValidationError(["Invalid subjects"]);
        
        // Check if both subjects are same.
        if(dto.Subject1Id == dto.Subject2Id)
            return Result<bool>.FromValidationError(["Both subjects are same"]);
        
        // Check if the combination does not exist.
        var subjectCombinationsExists = await _db.TimetableMasterSubjectCombinations
            .AnyAsync(m=>m.Subject1Id == dto.Subject1Id && m.Subject2Id == dto.Subject2Id && m.Id != id, cancellationToken);
        
        if(subjectCombinationsExists)
            return Result<bool>.FromValidationError(["The given subject combination already exists"]);

        // Get subject combination and validate it.
        var subjectCombination = await _db.TimetableMasterSubjectCombinations
            .FirstOrDefaultAsync(s=>s.SchoolId == user.SchoolId && s.Id == id, cancellationToken);
        
        if(subjectCombination is null)
            return Result<bool>.FromNotFoundError("The given subject combination is not found");
        
        // Update the subject combination.
        subjectCombination.Subject1Id = dto.Subject1Id;
        subjectCombination.Subject2Id = dto.Subject2Id;
        subjectCombination.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return new Result<bool>(true);
    }

    public async Task<Result<bool>> DeleteAsync(int id, string userId, CancellationToken cancellationToken = default)
    {
        // Get user along with the school id.
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if(user is null)
            return Result<bool>.FromPermissionDeniedError("Invalid user");

        // Get subject combination and validate it.
        var subjectCombination = await _db.TimetableMasterSubjectCombinations
            .FirstOrDefaultAsync(s=>s.SchoolId == user.SchoolId && s.Id == id, cancellationToken);
        
        if(subjectCombination is null)
            return Result<bool>.FromNotFoundError("The given subject combination is not found");
        
        // Delete the subject combination.
        _db.TimetableMasterSubjectCombinations.Remove(subjectCombination);
        await _db.SaveChangesAsync(cancellationToken);
        return new Result<bool>(true);
    }
}
