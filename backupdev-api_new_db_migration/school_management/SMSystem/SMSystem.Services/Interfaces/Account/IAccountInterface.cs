using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using SMSystem.Entity.ModelDTO.UserDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces.Account
{
    public interface IAccountInterface
    {

        Task<RegistrationResponseDTO> RegisterUser(UserForRegistration registeruser);
        Task<bool> LoginUser(LoginDTO login);
        
    }
}
