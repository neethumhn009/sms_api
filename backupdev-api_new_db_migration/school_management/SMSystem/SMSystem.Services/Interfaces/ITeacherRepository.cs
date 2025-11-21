using System;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Common;

namespace SMSystem.Services.Interfaces
{
    public interface ITeacherRepository
    {
        /// <summary>
        /// Unified method for teacher assignments - handles both subject and class teacher assignments
        /// </summary>
        public Task<ApiResult<string>> AssignTeacher(TeacherAssignmentDto assignDto, CancellationToken cancellationToken);

        /// <summary>
        /// Fetch all teachers for a given school with assigned subjects and classes
        /// </summary>
        /// <param name="schoolId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task<List<GetAllTeacherDto>> GetTeachersWithAssignedAsync(int schoolId, CancellationToken cancellationToken);
        Task<ApiResult<List<TeacherListResponseDto>>> GetTeachersByStageAndSubjectAsync(TeacherFilterRequest request, CancellationToken cancellationToken);

    }
}