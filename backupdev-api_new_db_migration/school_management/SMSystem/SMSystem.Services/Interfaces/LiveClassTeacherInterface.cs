using SMSystem.Entity.ModelDTO.LiveClassTeacherDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface LiveClassTeacherInterface
    {
        Task<List<LiveClassTeacher>> GetAllAsync(string TeacherId);
        Task<LiveClassTeacher?> GetLiveClassTeacherByIdAsync(int id);
        Task<LiveClassTeacher> AddLiveClassTeacherAsync(CreateLiveClassTeacherDTO liveClassTeacher);
        Task<LiveClassTeacher> UpdateLiveClassTeacherAsync(int Id, CreateLiveClassTeacherDTO liveClassTeacher);
        Task<LiveClassTeacher> DeleteLiveClassTeacherAsync(int id);
        Task<List<LiveClassTeacher>> GetFilteredMeetingsAsync(string teacherId, int? classId, int? divisionId, int? academicYearId);
       

    }
}
