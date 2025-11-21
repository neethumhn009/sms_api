using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AdminsuggestionDto
{
   public class CreatetransportfeedbackDTO
    {
        public required string transportAdminId { get; set; }
        public required string RecipientroleId { get; set; }
        public required List<string> RecipientIds { get; set; }
       
        public required string Message { get; set; }
        public int SchoolId { get; set; }
        public int AcademicyearId { get; set; }
      
        public transportfeedbackcategory transcategory { get; set; }

    }
    public class UserByRoleDTO
    {
        public string UserId { get; set; }
        public string? FullName { get; set; }
        public string? RoleName { get; set; }
    }

    public class feedbackRoleDTO
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
    }


}

