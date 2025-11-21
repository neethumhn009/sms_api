using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop.Infrastructure;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AcademicStageDto;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.StreamDTO;
using SMSystem.Entity.ModelDTO.SubjectDTO;
using SMSystem.Entity.ModelDTO.TimeTableMasterSubjectSplit;
using SMSystem.Entity.Models;
using SMSystem.Services.Common.Types;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository;

public class TimeTableMasterSubjectSplitRepository(ApplicationDbContext db): ITimeTableMasterSubjectSplitRepository
{
    /// <summary>
    /// Retrieves all subject split data for the specified user's school.
    /// </summary>
    /// <param name="userId">The ID of the user whose school's subject splits are to be retrieved.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation. If successful, a result containing an array of <see cref="TimeTableMasterSubjectSplitViewDto"/> objects is returned. Otherwise, it returns an error result such as permission denied if the user is not found.</returns>
    public async Task<Result<TimeTableMasterSubjectSplitViewDto[]>> GetAllAsync(int academicYearId, string userId, CancellationToken cancellationToken = default)
    {
        // Validate the user.
        var user = await db.Users.FirstOrDefaultAsync(p => p.Id == userId);
        if(user == null)
            return Result<TimeTableMasterSubjectSplitViewDto[]>.FromPermissionDeniedError("User not found");
        
        int schoolId = user.SchoolId;
        
        // Get all the subject split data for the school.
        var subjectSplits  = await db.TimeTableMasterSubjectSplits
            .Include(s => s.Stream)
            .Include(s=>s.AcademicsStage)
            .Include(s=>s.Subject1)
            .Include(s=>s.Subject2)
            .Include(s=>s.Subject3)
            .Include(s=>s.Class)
            .Where(p => p.SchoolId == schoolId && p.AcademicYearId == academicYearId)
            .Select(s => new TimeTableMasterSubjectSplitViewDto()
            {
                Id = s.Id,
                Class = new GetClassDTO()
                {
                    ClassId = s.ClassId,
                    Name = s.Class.Name,
                },
                Stream = s.Stream != null ? new GetStreamDTO()
                {
                    Id = s.Stream.Id,
                    StreamName = s.Stream.streamName,
                    StreamId = s.Stream.streamId,
                } : null,
                AcademicStage = new AcademicStageViewDto()
                {
                    Id = s.AcademicStageId,
                    LevelName = s.AcademicsStage.levelName,
                    LevelId = s.AcademicsStage.levelId,
                },
                Subject1 = new GetSubjectDTO()
                {
                    SubjectId = s.Subject1Id,
                    Name = s.Subject1.Name,
                    subjectcode = s.Subject1.Subjectcode
                },
                Subject2 = new GetSubjectDTO()
                {
                    SubjectId = s.Subject2Id,
                    Name = s.Subject2.Name,
                    subjectcode = s.Subject2.Subjectcode
                },
                Subject3 = s.Subject3 != null ? new GetSubjectDTO()
                {
                    SubjectId = s.Subject3.SubjectId,
                    Name = s.Subject3.Name,
                    subjectcode = s.Subject3.Subjectcode
                } : null,
            })
            .ToArrayAsync(cancellationToken);
        
        return Result<TimeTableMasterSubjectSplitViewDto[]>.FromSuccess(subjectSplits);
    }

    /// <summary>
    /// Retrieves the subject split data for a specific school based on the given subject split ID and user ID.
    /// </summary>
    /// <param name="id">The ID of the subject split to be retrieved.</param>
    /// <param name="userId">The ID of the user requesting the data, used to validate and determine the associated school.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation. If successful, a result containing a <see cref="TimeTableMasterSubjectSplitViewDto"/> object is returned. Otherwise, it returns an error result, such as permission denied if the user is not found or unauthorized.</returns>
    public async Task<Result<TimeTableMasterSubjectSplitViewDto?>> GetByIdAsync(int id, string userId, CancellationToken cancellationToken = default)
    {
        // Validate the user.
        var user = await db.Users.FirstOrDefaultAsync(p => p.Id == userId);
        if(user == null)
            return Result<TimeTableMasterSubjectSplitViewDto?>.FromPermissionDeniedError("User not found");
        
        int schoolId = user.SchoolId;
        
        // Get the subject split data for the school.
        var subjectSplitFromDb = await db.TimeTableMasterSubjectSplits
            .Include(s => s.Stream)
            .Include(s=>s.AcademicsStage)
            .Include(s=>s.Subject1)
            .Include(s=>s.Subject2)
            .Include(s=>s.Subject3)
            .Include(s=>s.Class)
            .Where(p => p.SchoolId == schoolId && p.Id == id)
            .Select(s => new TimeTableMasterSubjectSplitViewDto()
            {
                Id = s.Id,
                Class = new GetClassDTO()
                {
                    ClassId = s.ClassId,
                    Name = s.Class.Name,
                },
                Stream = s.Stream != null ? new GetStreamDTO()
                {
                    Id = s.Stream.Id,
                    StreamName = s.Stream.streamName,
                } : null,
                AcademicStage = new AcademicStageViewDto()
                {
                    Id = s.AcademicStageId,
                    LevelName = s.AcademicsStage.levelName,
                    LevelId = s.AcademicsStage.levelId,
                },
                Subject1 = new GetSubjectDTO()
                {
                    SubjectId = s.Subject1Id,
                    Name = s.Subject1.Name,
                    subjectcode = s.Subject1.Subjectcode,
                },
                Subject2 = new GetSubjectDTO()
                {
                    SubjectId = s.Subject2Id,
                    Name = s.Subject2.Name,
                    subjectcode = s.Subject2.Subjectcode,
                },
                Subject3 = s.Subject3 != null ? new GetSubjectDTO()
                {
                    SubjectId = s.Subject3.SubjectId,
                    Name = s.Subject3.Name,
                    subjectcode = s.Subject3.Subjectcode,
                } : null,
            })
            .FirstOrDefaultAsync(cancellationToken);
        
        if(subjectSplitFromDb is null)
            return Result<TimeTableMasterSubjectSplitViewDto?>.FromNotFoundError("The given subject split is not found");
        
        return Result<TimeTableMasterSubjectSplitViewDto?>.FromSuccess(subjectSplitFromDb);
    }

    /// <summary>
    /// Creates a new subject split for the specified user's school.
    /// </summary>
    /// <param name="dto">The data transfer object containing details for the subject split to be created.</param>
    /// <param name="userId">The ID of the user performing the action.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation. If successful, it returns a result with the ID of the newly created subject split. Otherwise, it returns an error result such as a validation error or permission denied if the user is not found.</returns>
    public async Task<Result<int?>> CreateAsync(TimeTableMasterSubjectSplitCreateDto dto, string userId, CancellationToken cancellationToken = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(p => p.Id == userId, cancellationToken);
        if(user == null)
            return Result<int?>.FromPermissionDeniedError("User not found");
        
        int schoolId = user.SchoolId;
        
        // Validating academic year.
        var academicYear = await db.AcademicYear
            .FirstOrDefaultAsync(a => a.AcademicYearId == dto.AcademicYearId && a.SchoolId == schoolId, cancellationToken);
        
        if(academicYear == null)
            return Result<int?>.FromValidationError(["Invalid academic year"]);
        
        // Check if the class is associated with the school.
        var isValidClass = await db.Classes
            .AnyAsync(c => c.ClassId == dto.ClassId && c.SchoolId == schoolId, cancellationToken);
        
        if(!isValidClass)
            return Result<int?>.FromValidationError(["Invalid class"]);
        
        // Check if the stream is associated with the school.
        if (dto.StreamId != null)
        {
            var isValidStream = await db.streamschool
                .AnyAsync(s => s.Id == dto.StreamId && s.schoolId == schoolId, cancellationToken);
            
            if(!isValidStream)
                return Result<int?>.FromValidationError(["Invalid stream"]);
        }
        
        // Validating subjects.
        int?[] subjectIds = [dto.Subject1Id, dto.Subject2Id, dto.Subject3Id];
        if(subjectIds.Count(s=>s == null) > 1 || subjectIds.Count(s=>s == 0) > 1)
            return Result<int?>.FromValidationError(["At least two subjects are required"]);
        
        // Ensuring the subjects are unique.
        if(subjectIds.Distinct().Count() != 3)
            return Result<int?>.FromValidationError(["All subjects must be unique"]);
        
        // Ensuring the subjects are of the specified class.
        var classSubjects = await db.ClassAndSubjects
            .Where(c => c.ClassId == dto.ClassId && subjectIds.Contains(c.SubjectId))
            .ToListAsync(cancellationToken);
        
        // if(classSubjects.Count() != subjectIds.Count(s=>s != null || s > 0))
        //     return Result<int?>.FromValidationError(["Invalid subjects"]);

        // If a stream is selected, validate and make sure that the subject belongs to the streams also.
        if (dto.StreamId != null)
        {
            var subjectStreams = await db.Subjectstream
                .Where(s => s.streamId == dto.StreamId && subjectIds.Contains(s.SubjectId))
                .ToListAsync(cancellationToken);
            
            if(subjectStreams.Count != subjectIds.Count())
                return Result<int?>.FromValidationError(["Invalid subjects selected for the stream"]);
        }
        
        // TODO: The validation fails if the subjects are given in a different order. This requirement was not clear at the time of development.
        // Checking if no similar subject splits exists in the database.
        var subjectSplitExists = await db.TimeTableMasterSubjectSplits
            .AnyAsync(s => s.StreamId == dto.StreamId &&
                                      s.ClassId == dto.ClassId &&
                                      s.SchoolId == schoolId &&
                                      s.Subject1Id == dto.Subject1Id &&
                                      s.Subject2Id == dto.Subject2Id &&
                                      s.Subject3Id == dto.Subject3Id, cancellationToken);
        
        if(subjectSplitExists)
            return Result<int?>.FromValidationError(["Similar subject split already exists"]);

        var subjectSplit = new TimeTableMasterSubjectSplit()
        {
            StreamId = dto.StreamId,
            ClassId = dto.ClassId,
            SchoolId = schoolId,
            Subject1Id = dto.Subject1Id,
            Subject2Id = dto.Subject2Id,
            Subject3Id = dto.Subject3Id,
            AcademicStageId = dto.AcademicStageId,
            AcademicYearId = dto.AcademicYearId
        };
        await db.TimeTableMasterSubjectSplits.AddAsync(subjectSplit, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return Result<int?>.FromSuccess(subjectSplit.Id);
    }
    
    /// <summary>
    /// Updates the subject split data for a specific school based on the given subject split ID and user ID.
    /// </summary>
    /// <param name="id">The ID of the subject split to be updated.</param>
    /// <param name="dto">The data transfer object containing details for the subject split to be updated.</param>
    /// <param name="userId">The ID of the user performing the action.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation. If successful, it returns a result with a boolean value indicating whether the update was successful. Otherwise, it returns an error result such as a validation error or permission denied if the user is not found.</returns>
    public async Task<Result<bool>> UpdateAsync(int id, TimeTableMasterSubjectSplitCreateDto dto, string userId, CancellationToken cancellationToken = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if(user is null)
            return Result<bool>.FromPermissionDeniedError("Invalid user");
        
        int schoolId = user.SchoolId;
        
        // Check if the record trying to edit exists.
        var subjectSplitFromDb = await db.TimeTableMasterSubjectSplits
            .FirstOrDefaultAsync(s=>s.Id == id && s.SchoolId == schoolId, cancellationToken);
        
        if(subjectSplitFromDb == null)
            return Result<bool>.FromNotFoundError("The given subject split is not found");
        
        // Validating subject ids.
        int?[] subjectIds = [dto.Subject1Id, dto.Subject2Id, dto.Subject3Id];
        if(subjectIds.Count(s=>s == null) > 1 || subjectIds.Count(s=>s == 0) > 1)
            return Result<bool>.FromValidationError(["At least two subjects are required"]);
        
        // Ensuring the subjects are unique.
        if(subjectIds.Distinct().Count() != 3)
            return Result<bool>.FromValidationError(["All subjects must be unique"]);
        
        // Ensuring the subjects exists in the database.
        var subjectsFromDb = await db.Subject
            .Where(s => subjectIds.Contains(s.SubjectId))
            .ToArrayAsync(cancellationToken);
        
        // if(subjectsFromDb.Length != subjectIds.Count())
        //     return Result<bool>.FromValidationError(["Invalid subjects"]);
        
        // Check if the subjects can be added by the current user.
        var subjectsCount = await db.Subject
            .Where(s => s.SchoolId == user.SchoolId)
            .Where(s => subjectIds.Contains(s.SubjectId))
            .CountAsync(cancellationToken);
        
        // Check if the combination does not exist.
        var subjectCombinationsExists = await db.TimeTableMasterSubjectSplits
            .AnyAsync(m=>m.Subject1Id == dto.Subject1Id && 
                         m.Subject2Id == dto.Subject2Id && 
                         m.Subject3Id == dto.Subject3Id &&
                         m.SchoolId == schoolId &&
                         m.ClassId == dto.ClassId &&
                         m.StreamId == dto.StreamId &&
                         m.Id != id, cancellationToken);
        
        // Update the subject combination.
        subjectSplitFromDb.ClassId = dto.ClassId;
        subjectSplitFromDb.StreamId = dto.StreamId;
        subjectSplitFromDb.Subject1Id = dto.Subject1Id;
        subjectSplitFromDb.Subject2Id = dto.Subject2Id;
        subjectSplitFromDb.Subject3Id = dto.Subject3Id;
        await db.SaveChangesAsync(cancellationToken);
        return new Result<bool>(true);
    }

    /// <summary>
    /// Deletes a specific subject split record associated with the given ID and user's school.
    /// </summary>
    /// <param name="id">The ID of the subject split record to be deleted.</param>
    /// <param name="userId">The ID of the user whose school's subject split record is to be deleted.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>   
    /// <returns>A task representing the asynchronous operation. If successful, a result containing <see cref="bool"/> true is returned. Otherwise, it returns an error result, such as not found if the record does not exist or permission denied if the user is invalid.</returns>
    public async Task<Result<bool>> DeleteAsync(int id, string userId, CancellationToken cancellationToken = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if(user is null)
            return Result<bool>.FromPermissionDeniedError("Invalid user");
        
        int schoolId = user.SchoolId;
        
        // Check if the record trying to edit exists.
        var subjectSplitFromDb = await db.TimeTableMasterSubjectSplits
            .FirstOrDefaultAsync(s=>s.Id == id && s.SchoolId == schoolId, cancellationToken);
        
        if(subjectSplitFromDb == null)
            return Result<bool>.FromNotFoundError("The given subject split is not found");
        
        db.TimeTableMasterSubjectSplits.Remove(subjectSplitFromDb);
        await db.SaveChangesAsync(cancellationToken);
        return new Result<bool>(true);
    }
}
