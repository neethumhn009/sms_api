using SMSystem.Entity.ModelDTO.UserDTO.AdminLoginDTO;
using SMSystem.Entity.ModelDTO.UserDTO.AdminRegistrationDTO;
using SMSystem.Entity.Models.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers.AdminMappers
{
    public static class AdminRegistrationMapper
    {
        public static GetAdminRegistrationDTO ToGetAdminLogin(this AdminRegistration adminRegistration)
        {
            return new GetAdminRegistrationDTO
            { 
                Username = adminRegistration.Username,
                Password = adminRegistration.Password,
                ConfirmPassword = adminRegistration.ConfirmPassword,
                Mobile = adminRegistration.Mobile,
            };
        }
        public static AdminRegistration ToCreateAdminRegistration(this CreateAdminRegistrationDTO adminRegistrationDTO)
        {
            return new AdminRegistration
            {
                
                Password = adminRegistrationDTO.Password,
                ConfirmPassword = adminRegistrationDTO.ConfirmPassword,
                Mobile = adminRegistrationDTO.Mobile,
            };
        }
       }
    
}
