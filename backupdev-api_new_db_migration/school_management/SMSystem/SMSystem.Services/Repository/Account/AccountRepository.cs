using Microsoft.AspNetCore.Identity;
using Microsoft.Identity.Client;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.UserDTO;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SMSystem.Services.Repository.Account
{
    public class AccountRepository : IAccountInterface

    {
        private readonly ApplicationDbContext _context;

        public AccountRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public Task<bool> LoginUser(LoginDTO login)
        {
            throw new NotImplementedException();
        }

        public Task<RegistrationResponseDTO> RegisterUser(UserForRegistration registeruser)
        {
            throw new NotImplementedException();
        }
    }
}
