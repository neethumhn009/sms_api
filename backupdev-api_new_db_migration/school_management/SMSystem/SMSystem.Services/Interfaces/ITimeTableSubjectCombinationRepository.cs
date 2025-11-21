using SMSystem.Entity.ModelDTO.TimeTableMasterSubjectCombinationDto;
using SMSystem.Services.Common.Types;

namespace SMSystem.Services.Interfaces;

public interface ITimeTableSubjectCombinationRepository
{
    // TODO: User id should be removed from the repository once user auth is properly implemented.
    /// <summary>
    /// Get all subject combinations for a given school based on the user id.
    /// </summary>
    /// <param name="userId">Id of the currently logged in user.</param>
    /// <returns>
    /// A list of subject combinations.
    /// </returns>
    Task<Result<TimeTableMasterSubjectCombinationViewDto[]?>> GetAllAsync(int academicYearId, string userId);

    // TODO: User id should be removed from the repository once user auth is properly implemented.
    /// <summary>
    /// Get a subject combination by id.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="userId"></param>
    /// <returns></returns>
    Task<Result<TimeTableMasterSubjectCombinationViewDto?>> GetByIdAsync(int id, string userId);
    
    // TODO: User id should be removed from the repository once user auth is properly implemented.
    /// <summary>
    /// Create a new subject combination.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Result<int>> CreateAsync(TimeTableMasterSubjectCombinationCreateDto dto, string userId, CancellationToken cancellationToken = default);
    
    // TODO: User id should be removed from the repository once user auth is properly implemented.
    /// <summary>
    /// Update a subject combination.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Result<bool>> DeleteAsync(int id, string userId, CancellationToken cancellationToken = default);

    // TODO: User id should be removed from the repository once user auth is properly implemented.
    /// <summary>
    /// Update a subject combination.
    /// </summary>
    /// <param name="id">The id of the subject combination being updated.</param>
    /// <param name="dto">The subject combination data.</param>
    /// <param name="userId">Id of the user performing the action.</param>
    /// <param name="cancellationToken">Cancellation token for the async activity.</param>
    /// <returns>
    /// A result indicating whether the operation was successful.
    /// </returns>
    Task<Result<bool>> UpdateAsync(int id, TimeTableMasterSubjectCombinationCreateDto dto, string userId, CancellationToken cancellationToken = default);
}
