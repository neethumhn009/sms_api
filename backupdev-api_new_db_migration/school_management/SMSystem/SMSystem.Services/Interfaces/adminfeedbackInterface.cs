using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.AdminsuggestionDto;
using SMSystem.Entity.Models;


namespace SMSystem.Services.Interfaces
{
    public interface adminfeedbackInterface
    {
        Task<List<object>> GetSuggestionsBySchoolIdAsync(int schoolId);
        Task<List<ParentSuggestion>> GetSuggestionsToAdminsAsync(int schoolId, int academicYearId);
        Task<List<TeacherSuggestion>> GetSuggestionsForAdminAsync(int schoolId, int academicYearId);
        Task<List<Adminsuggestion>> CreateAdminSuggestionsAsync(CreateAdminSuggestionDTO dto);
        Task<string> replyadminsuggestions(CreateAdminReply dto);
        Task<List<AdminSuggestionWithRepliesDTO>>GetSuggestionsByAdminToTeachersAsync(string adminId);
        Task<List<parentsuggestionrepliesdto>>GetsuggestionbyparenttoadminAsync(string adminId);


    }
}
