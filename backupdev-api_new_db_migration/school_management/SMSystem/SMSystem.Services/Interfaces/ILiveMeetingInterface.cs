using SMSystem.Entity.ModelDTO.LiveMeetingDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SMSystem.Entity.ModelDTO.LiveMeetingDTO.CreateByClassLiveMeetingDTO;

namespace SMSystem.Services.Interfaces
{
    public interface ILiveMeetingInterface
    {

        Task<GetLiveMeetingDTO> CreateLiveMeetingAsync(CreateLiveMeetingDTO meetingDTO);
        Task<GetLiveMeetingDTO> GetLiveMeetingByIdAsync(int meetingId);
        Task<List<GetLiveMeetingDTO>> GetAllLiveMeetingsAsync(int schoolId, int? academicYearId = null);
        Task<GetLiveMeetingDTO> UpdateLiveMeetingAsync(UpdateLiveMeetingDTO meetingDTO);
        Task<bool> DeleteLiveMeetingAsync(int meetingId);
        Task<List<GetLiveMeetingDTO>> GetLiveMeetingsByTeacherIdAsync(string teacherId, int? academicYearId = null);
        Task<List<GetLiveMeetingDTO>> GetLiveMeetingsByParentIdAsync(string parentId, int? academicYearId = null);
        Task<List<GetLiveMeetingDTO>> SearchLiveMeetingsAsyncByAdmin(
       int schoolId,
        int? academicYearId,
       string title = null,
       TimeOnly? startTime = null,
       TimeOnly? endTime = null,
       int? classId = null,
       DateTime? date = null,
       string status = null,
       string searchTerm = null,
       string orderBy = null, // New parameter for ordering
       bool ascending = true);
        Task<List<LiveMeetingDto>> GetLiveMeetingsForTeacherAsync(string teacherId, int academicYearId);

    }
}

