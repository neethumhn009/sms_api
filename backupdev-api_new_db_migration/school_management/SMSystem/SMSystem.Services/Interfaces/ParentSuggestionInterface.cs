using SMSystem.Entity.ModelDTO.AdminsuggestionDto;
using SMSystem.Entity.ModelDTO.ParentSuggestionDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ParentSuggestionInterface
    {
        Task<List<ParentSuggestion>> GetAllAsync(int schoolId);
        Task<ParentSuggestion?> GetParentSuggestionByIdAsync(int id);
        Task<List<ParentSuggestion?>> GetParentSuggestionByRoleAsync(string id);
        Task<ParentSuggestion> CreateParentSuggestionAsync(ParentSuggestion parentSuggestion);
        Task<ParentSuggestion> UpdateParentSuggestionAsync(int Id, ParentSuggestion parentSuggestion);
        Task<ParentSuggestion> DeleteParentSuggestionAsync(int id);
        Task<List<Adminsuggestion>> GetSuggestionsForParentAsync(int schoolId, int academicYearId, string parentId,int studentId);
        Task<List<TeacherSuggestion>> GetSuggestionsForParentAsync(string parentId, int academicYearId,int studentId);
        Task<string> SaveReplyBySuggestionIdAsync(SaveSuggestionReplyDTO dto);
        Task<List<SubjectInfoDTO>> GetSubjectsByClassDivisionSchoolAsync(int classId, int divisionId, int schoolId);
        Task<List<TeacherInfoDTO>> GetTeachersBySubjectClassDivisionAsync(int subjectId, int classId, int divisionId);
        Task<List<AdminSuggestionWithRepliesDTO>> GetreplyByAdminToparentAsync(string teacherId,int studentId);
        Task<List<parentsuggestionrepliesdto>> GetreplybyteachertoparentAsync(string ParentId,int studentId);
    }
}
