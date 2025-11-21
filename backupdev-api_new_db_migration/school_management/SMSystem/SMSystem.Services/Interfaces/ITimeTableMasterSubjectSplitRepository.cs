using SMSystem.Entity.ModelDTO.TimeTableMasterSubjectSplit;
using SMSystem.Services.Common.Types;

namespace SMSystem.Services.Interfaces;

public interface ITimeTableMasterSubjectSplitRepository
{
    /// <summary>
    /// Retrieves all subject split data for the specified user's school.
    /// </summary>
    /// <param name="userId">The ID of the user whose school's subject splits are to be retrieved.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation. If successful, a result containing an array of <see cref="TimeTableMasterSubjectSplitViewDto"/> objects is returned. Otherwise, it returns an error result such as permission denied if the user is not found.</returns>
    Task<Result<TimeTableMasterSubjectSplitViewDto[]>> GetAllAsync(int academicYearId, string userId, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves the subject split data for a specific school based on the given subject split ID and user ID.
    /// </summary>
    /// <param name="id">The ID of the subject split to be retrieved.</param>
    /// <param name="userId">The ID of the user requesting the data, used to validate and determine the associated school.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation. If successful, a result containing a <see cref="TimeTableMasterSubjectSplitViewDto"/> object is returned. Otherwise, it returns an error result, such as permission denied if the user is not found or unauthorized.</returns>
    Task<Result<TimeTableMasterSubjectSplitViewDto?>> GetByIdAsync(int id, string userId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a new subject split for the specified user's school.
    /// </summary>
    /// <param name="dto">The data transfer object containing details for the subject split to be created.</param>
    /// <param name="userId">The ID of the user performing the action.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation. If successful, it returns a result with the ID of the newly created subject split. Otherwise, it returns an error result such as a validation error or permission denied if the user is not found.</returns>
    Task<Result<int?>> CreateAsync(TimeTableMasterSubjectSplitCreateDto dto, string userId, CancellationToken cancellationToken);

    /// <summary>
    /// Updates the subject split data for a specific school based on the given subject split ID and user ID.
    /// </summary>
    /// <param name="id">The ID of the subject split to be updated.</param>
    /// <param name="dto">The data transfer object containing details for the subject split to be updated.</param>
    /// <param name="userId">The ID of the user performing the action.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation. If successful, it returns a result with a boolean value indicating whether the update was successful. Otherwise, it returns an error result such as a validation error or permission denied if the user is not found.</returns>
    Task<Result<bool>> UpdateAsync(int id, TimeTableMasterSubjectSplitCreateDto dto, string userId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a specific subject split record associated with the given ID and user's school.
    /// </summary>
    /// <param name="id">The ID of the subject split record to be deleted.</param>
    /// <param name="userId">The ID of the user whose school's subject split record is to be deleted.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>   
    /// <returns>A task representing the asynchronous operation. If successful, a result containing <see cref="bool"/> true is returned. Otherwise, it returns an error result, such as not found if the record does not exist or permission denied if the user is invalid.</returns>
    Task<Result<bool>> DeleteAsync(int id, string userId, CancellationToken cancellationToken);
}
