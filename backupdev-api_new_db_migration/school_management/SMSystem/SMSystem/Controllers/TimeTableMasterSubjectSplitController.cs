using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.TimeTableMasterSubjectSplit;
using SMSystem.Services.Common.Types;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers;

/// <summary>
/// This controller handles the operations related to managing subject splits
/// within the timetable master data, such as retrieving, creating, updating,
/// and deleting information.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class TimeTableMasterSubjectSplitController(ITimeTableMasterSubjectSplitRepository repository) : ControllerBase
{
    // TODO: The user ID should be retrieved from the claims principal in the future once authentication and authorization is implemented.
    /// <summary>
    /// Retrieves a collection of TimeTableMasterSubjectSplit records.
    /// </summary>
    /// <param name="userId">The identifier of the user requesting the data.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An IActionResult containing the result of the operation, with the data being an array of TimeTableMasterSubjectSplitViewDto wrapped in a Result object.</returns>
    [HttpGet("{academicYearId:int}/all")]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectSplitViewDto[]>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectSplitViewDto[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectSplitViewDto[]>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync([FromRoute]int academicYearId, [FromQuery]string userId, CancellationToken cancellationToken)
    {
        var result = await repository.GetAllAsync(academicYearId, userId!, cancellationToken);
        return result.ToActionResult();
    }
    
    // TODO: The user ID should be retrieved from the claims principal in the future once authentication and authorization is implemented.
    /// <summary>
    /// Retrieves a single TimeTableMasterSubjectSplit record by its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the TimeTableMasterSubjectSplit record to retrieve.</param>
    /// <param name="userId">The identifier of the user requesting the data.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>An IActionResult containing the result of the operation, with the data being a TimeTableMasterSubjectSplitViewDto wrapped in a Result object.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectSplitViewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectSplitViewDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectSplitViewDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAsync([FromRoute]int id, [FromQuery]string userId, CancellationToken cancellationToken)
    {
        var result = await repository.GetByIdAsync(id, userId, cancellationToken);
        return result.ToActionResult();
    }

    // TODO: The user ID should be retrieved from the claims principal in the future once authentication and authorization is implemented.
    /// <summary>
    /// Creates a new TimeTableMasterSubjectSplit record.
    /// </summary>
    /// <param name="userId">The identifier of the user performing the operation.</param>
    /// <param name="dto">The data transfer object containing the details of the TimeTableMasterSubjectSplit to be created.</param>
    /// <param name="cancellationToken">The token used to cancel the operation if necessary.</param>
    /// <returns>An IActionResult containing the result of the operation, with the data being the identifier of the newly created record wrapped in a Result object.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Result<int?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<int?>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PostAsync([FromQuery]string userId, [FromBody]TimeTableMasterSubjectSplitCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await repository.CreateAsync(dto, userId, cancellationToken);
        return result.ToActionResult();
    }

    // TODO: The user ID should be retrieved from the claims principal in the future once authentication and authorization is implemented.
    /// <summary>
    /// Updates an existing TimeTableMasterSubjectSplit record with the specified identifier and data.
    /// </summary>
    /// <param name="id">The identifier of the record to update.</param>
    /// <param name="dto">The data transfer object containing the updated data for the record.</param>
    /// <param name="userId">The identifier of the user performing the update operation.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An IActionResult indicating the result of the operation, with the data being a boolean value wrapped in a Result object.</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutAsync([FromRoute]int id, [FromBody]TimeTableMasterSubjectSplitCreateDto dto, [FromQuery]string userId, CancellationToken cancellationToken)
    {
        var result = await repository.UpdateAsync(id, dto, userId, cancellationToken);
        return result.ToActionResult();
    }
    
    // TODO: The user ID should be retrieved from the claims principal in the future once authentication and authorization is implemented.
    /// <summary>
    /// Deletes a specific TimeTableMasterSubjectSplit record based on the given identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the TimeTableMasterSubjectSplit record to delete.</param>
    /// <param name="userId">The identifier of the user performing the delete operation.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An IActionResult containing the result of the delete operation, wrapped in a Result&lt;bool&gt; object.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync([FromRoute]int id, [FromQuery]string userId, CancellationToken cancellationToken)
    {
        var result = await repository.DeleteAsync(id, userId, cancellationToken);
        return result.ToActionResult();   
    }
}
