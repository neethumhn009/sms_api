using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.TimeTableMasterSubjectCombinationDto;
using SMSystem.Services.Common.Types;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers;

/// <summary>
/// This controller manages operations involving timetable master subject combinations,
/// including retrieval, creation, updating, and deletion of subject combination data.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class TimeTableMasterSubjectCombinationController(ITimeTableSubjectCombinationRepository repository) : ControllerBase
{
    // TODO: The user ID should be retrieved from the claims principal in the future once authentication and authorization is implemented.
    /// <summary>
    /// Retrieves a collection of TimeTableMasterSubjectCombination records.
    /// </summary>
    /// <param name="userId">The identifier of the user requesting the data.</param>
    /// <param name="academicYearId">The identifier of academic year.</param>
    /// <returns>An IActionResult containing the result of the operation, with the data being an array of TimeTableMasterSubjectCombinationViewDto wrapped in a Result object.</returns>
    [HttpGet("{academicYearId}/all")]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectCombinationViewDto[]>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectCombinationViewDto[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectCombinationViewDto[]>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll([FromRoute]int academicYearId, [FromQuery]string userId)
    {
        var result = await repository.GetAllAsync(academicYearId, userId!);
        return result.ToActionResult();
    }

    // TODO: The user ID should be retrieved from the claims principal in the future once authentication and authorization is implemented.
    /// <summary>
    /// Retrieves a specific timetable master subject combination record by its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the subject combination.</param>
    /// <param name="userId">The identifier of the user requesting the data.</param>
    /// <returns>An IActionResult containing the result of the operation, with the data being a TimeTableMasterSubjectCombinationViewDto wrapped in a Result object.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectCombinationViewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectCombinationViewDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<TimeTableMasterSubjectCombinationViewDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute]int id, [FromQuery]string userId)
    {
        var result = await repository.GetByIdAsync(id, userId);
        return result.ToActionResult();
    }
    
    // TODO: The user ID should be retrieved from the claims principal in the future once authentication and authorization is implemented.
    /// <summary>
    /// Creates a new timetable master subject combination record.
    /// </summary>
    /// <param name="userId">The identifier of the user creating the record.</param>
    /// <param name="dto">The data transfer object containing the details of the subject combination to be created.</param>
    /// <returns>An IActionResult containing the result of the operation, with the data being the identifier of the newly created record, wrapped in a Result object.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Result<int?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<int?>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post([FromQuery]string userId, [FromBody]TimeTableMasterSubjectCombinationCreateDto dto)
    {
        var result = await repository.CreateAsync(dto, userId);
        return result.ToActionResult();
    }

    // TODO: The user ID should be retrieved from the claims principal in the future once authentication and authorization is implemented.
    /// <summary>
    /// Updates an existing TimeTableMasterSubjectCombination record with the provided data.
    /// </summary>
    /// <param name="id">The identifier of the TimeTableMasterSubjectCombination to update.</param>
    /// <param name="dto">The data transfer object containing the updated details of the TimeTableMasterSubjectCombination.</param>
    /// <param name="userId">The identifier of the user requesting the update operation.</param>
    /// <returns>An IActionResult indicating the result of the update operation, with the result being a boolean value wrapped in a Result object.</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put([FromRoute]int id, [FromBody]TimeTableMasterSubjectCombinationCreateDto dto, [FromQuery]string userId)
    {
        var result = await repository.UpdateAsync(id, dto, userId);
        return result.ToActionResult();
    }

    // TODO: The user ID should be retrieved from the claims principal in the future once authentication and authorization is implemented.
    /// <summary>
    /// Deletes a specific timetable master subject combination record based on the provided identifier.
    /// </summary>
    /// <param name="id">The identifier of the subject combination to delete.</param>
    /// <param name="userId">The identifier of the user requesting the deletion.</param>
    /// <returns>An IActionResult containing the result of the operation, including a success status and any associated messages or errors.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute]int id, [FromQuery]string userId)
    {
        var result = await repository.DeleteAsync(id, userId);
        return result.ToActionResult();
    }
}
