using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.ClasstimetableDTO;
using SMSystem.Entity.ModelDTO.TimeTableDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Common.Types;

namespace SMSystem.Services.Interfaces
{
    public interface ITimetableRepostory
    {
        Task<ApiResult<string>> TimetableInputs(int schoolId, CancellationToken cancellationToken);

        // New methods for timetable setup
        Task<ApiResult<TimetableSetupResponseDto>> CreateTimetableSetup(TimetableSetupDto setupDto, CancellationToken cancellationToken);
        Task<ApiResult<TimetableSetupResponseDto>> UpdateTimetableSetup(int setupId, TimetableSetupDto setupDto, CancellationToken cancellationToken);
        Task<Result<TimetableSetupResponseDto>> GetTimetableSetup(int schoolId, int academicYearId, int academicStageId,
            CancellationToken cancellationToken);
        Task<ApiResult<bool>> DeleteTimetableSetup(int setupId, CancellationToken cancellationToken);
        Task<Result<int>> CreateTimetable(TimeTableCreateDto dto, CancellationToken cancellationToken);
        Task<Result<TimetableViewDto[]>> GetAll(int schoolId, CancellationToken cancellationToken);
        Task<Result<bool>> PublishAsync(int timeTableId, CancellationToken cancellationToken);
        Task<Result<TimetableViewDto?>> GetById(int timetableId, CancellationToken cancellationToken);
        Task<Result<bool>> UpdateTimetable(int timetableId, TimetableUpdateDto dto, CancellationToken cancellationToken);
    }
}
