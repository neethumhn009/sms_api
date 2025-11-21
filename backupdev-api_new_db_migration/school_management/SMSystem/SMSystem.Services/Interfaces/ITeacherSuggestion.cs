using SMSystem.Entity.ModelDTO.AdminsuggestionDto;
using SMSystem.Entity.ModelDTO.ParentSuggestionDTO;
using SMSystem.Entity.ModelDTO.TeacherSuggestionDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ITeacherSuggestion
    { 
        Task CreateTeacherSuggestionAsync(TeacherSuggestion teacherSuggestion);
        Task<IList<GetTeacherSuggestionResponseDto>> GetTeacherSuggestionAsync(string teacherId, string requestScheme, string requestHost);
        Task<ReplyToTeacherSuggestionDto>CreateReplyToTeacherSuggestionAsync(TeacherSuggestionReplyDto teacherSuggestionReplyDto);
        Task<IList<ReplyToTeacherSuggestionDto>> GetReplyToTeacherSuggestionAsync(int suggestionId);
        Task<List<ParentSuggestion>> GetSuggestionsForTeacherAsync(int academicYearId, string teacherId);
        Task<List<Adminsuggestion>> GetAdminSuggestionsForTeacherAsync(string teacherId, int academicYearId);
        Task<string> SaveReplyBySuggestionIdAsync(SaveSuggestionReplyDTO dto);
        Task<ParentDetailsDTO?> GetParentDetailsAsync(int classId, int divisionId, int studentId);

        Task<List<TeacherDTO>> GetTeachersBySubjectAsync(int subjectId);
        Task<List<AdminSuggestionWithRepliesDTO>> GetreplyByAdminToTeachersAsync(string teacherId);
        Task<List<parentsuggestionrepliesdto>> GetreplybyparenttoadminAsync(string teacherId);


    }
}
