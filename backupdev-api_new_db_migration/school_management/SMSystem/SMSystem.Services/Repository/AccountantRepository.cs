using Microsoft.AspNetCore.Identity;
using SMSystem.Entity.ModelDTO.AccountantDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class AccountantRepository : IAccountantRepository
    {
        private readonly UserManager<Applicationuser> _userManager;

        public AccountantRepository(UserManager<Applicationuser> userManager)
        {
            _userManager = userManager;
        }

        //public async Task<Accountant?> RegisterAsync(RegisterAccountantDto dto)
        //{
        //    var accountant = AccountantMapper.ToEntity(dto);

        //    var result = await _userManager.CreateAsync(accountant, dto.Password);
        //    if (!result.Succeeded)
        //    {
        //        return null;
        //    }

        //    // assign Accountant role
        //    var roleResult = await _userManager.AddToRoleAsync(accountant, "Accountant");
        //    if (!roleResult.Succeeded)
        //    {
        //        await _userManager.DeleteAsync(accountant); 
        //        return null;
        //    }

        //    return accountant;
        //}
    }
}
