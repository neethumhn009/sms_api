using SMSystem.Entity.ModelDTO.AdminsuggestionDto;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface Itransportfeedbackrepository
    {
        Task<TransportAdminfeedback> CreateFeedbackAsync(CreatetransportfeedbackDTO dto);
        Task<List<UserByRoleDTO>> GetUsersByRoleIdAsync(string roleId);
        Task<List<feedbackRoleDTO>> GetTransportRolesAsync();

    }
}
