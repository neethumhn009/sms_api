using SMSystem.Services.Common.Types;
using SMSystem.Services.Dtos.TeacherRequirement;

namespace SMSystem.Services.Interfaces;

/// <summary>
/// Provides a repository interface for managing teacher requirements.
/// </summary>
public interface ITeacherRequirementRepository
{
    /// <summary>
    /// Asynchronously retrieves all teacher requirements for a academic year.
    /// </summary>
    /// <param name="academicYearId">The identifier of the academic year.</param>
    /// <returns>A task that represents the result of the operation. The task result contains an array of <see cref="TeacherRequirementFlatViewDto"/> objects if successful, or an error message otherwise.</returns>
    Task<Result<TeacherRequirementFlatViewDto[]>> GetAllAsync(int academicYearId);

    /// <summary>
    /// Asynchronously retrieves a teacher requirement by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the teacher requirement to retrieve.</param>
    /// <returns>A task that represents the result of the operation. The task result contains a <see cref="TeacherRequirementFlatViewDto"/> object if found, or null if not found, along with an error message if the operation fails.</returns>
    Task<Result<TeacherRequirementFlatViewDto?>> GetByIdAsync(int id);

    /// <summary>
    /// Asynchronously creates a new teacher requirement record using the provided create DTO.
    /// </summary>
    /// <param name="dto">The create DTO containing the data for the new teacher requirement.</param>
    /// <returns>A task that represents the result of the operation. The task result contains a <see cref="TeacherRequirementFlatViewDto"/> if successful, or an error message otherwise.</returns>
    Task<Result<int>> CreateAsync(TeacherRequirementCreateDto dto);

    /// <summary>
    /// Asynchronously updates an existing teacher requirement in the system.
    /// </summary>
    /// <param name="id">The unique identifier of the teacher requirement to update.</param>
    /// <param name="dto">The updated teacher requirement data, including academic year, stage, subject, teacher, class, division, and period requirements.</param>
    /// <returns>A task that represents the result of the operation. The task result contains a boolean value indicating whether the update was successful, or an error message otherwise.</returns>
    Task<Result<bool>> UpdateAsync(int id, TeacherRequirementCreateDto dto);

    /// <summary>
    /// Asynchronously deletes a teacher requirement by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the teacher requirement to delete.</param>
    /// <returns>A task that represents the result of the operation. The task result contains true if the record was successfully deleted, or an error message otherwise.</returns>
    Task<Result<bool>> DeleteAsync(int id);
}