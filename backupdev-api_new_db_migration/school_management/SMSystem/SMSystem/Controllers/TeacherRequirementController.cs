using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Dtos.TeacherRequirement;
using SMSystem.Services.Common.Types;

namespace SMSystem.Controllers;

/// <summary>
/// Controller for managing teacher requirements.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class TeacherRequirementController : ControllerBase
{
    private readonly ITeacherRequirementRepository _teacherRequirementRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="TeacherRequirementController"/> class.
    /// </summary>
    /// <param name="teacherRequirementRepository">The teacher requirement repository.</param>
    /// <param name="logger">The logger.</param>
    public TeacherRequirementController(
        ITeacherRequirementRepository teacherRequirementRepository,
        ILogger<TeacherRequirementController> logger)
    {
        _teacherRequirementRepository = teacherRequirementRepository ?? throw new ArgumentNullException(nameof(teacherRequirementRepository));
    }

    /// <summary>
    /// Gets all teacher requirements for a specific academic year.
    /// </summary>
    /// <param name="academicYearId">The academic year identifier.</param>
    /// <returns>A list of teacher requirements.</returns>
    [HttpGet("academic-year/{academicYearId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TeacherRequirementFlatViewDto[]))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(int academicYearId)
    {
        var result = await _teacherRequirementRepository.GetAllAsync(academicYearId);
        return result.ToActionResult();
    }

    /// <summary>
    /// Gets a teacher requirement by its unique identifier.
    /// </summary>
    /// <param name="id">The teacher requirement identifier.</param>
    /// <returns>The teacher requirement if found; otherwise, a 404 Not Found response.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TeacherRequirementFlatViewDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _teacherRequirementRepository.GetByIdAsync(id);
        return result.ToActionResult();
    }

    /// <summary>
    /// Creates a new teacher requirement.
    /// </summary>
    /// <param name="dto">The teacher requirement data.</param>
    /// <returns>The created teacher requirement.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(TeacherRequirementFlatViewDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] TeacherRequirementCreateDto dto)
    {
        var result = await _teacherRequirementRepository.CreateAsync(dto);
        return result.ToActionResult();
    }

    /// <summary>
    /// Updates an existing teacher requirement.
    /// </summary>
    /// <param name="id">The teacher requirement identifier.</param>
    /// <param name="dto">The updated teacher requirement data.</param>
    /// <returns>No content if the update was successful; otherwise, an error response.</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(int id, [FromBody] TeacherRequirementCreateDto dto)
    {
        var result = await _teacherRequirementRepository.UpdateAsync(id, dto);
        return result.ToActionResult();
    }

    /// <summary>
    /// Deletes a teacher requirement by its identifier.
    /// </summary>
    /// <param name="id">The teacher requirement identifier.</param>
    /// <returns>No content if the deletion was successful; otherwise, an error response.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _teacherRequirementRepository.DeleteAsync(id);
        return result.ToActionResult();
    }
}