using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.UserDTO.AdminRegistrationDTO
{
    public class GetAdminRegistrationDTO
    {
        public string? Username { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
        public string? Mobile { get; set; }
    }
}
