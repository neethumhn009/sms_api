using Microsoft.CodeAnalysis.CSharp.Syntax;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.ModelDTO.UserDTO.AdminLoginDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers.AdminMappers
{
    public  static class AdminLoginMapper
    {
        public static GetAdminLoginDTO ToGetAdminLogin(this AdminLogin adminLogin)
        {
            return new GetAdminLoginDTO
            {
              Password= adminLogin.Password,
              UserName= adminLogin.UserName,
            };
        }
        public static AdminLogin ToCreateAdminLogin(this CreateAdminLoginDTO adminLoginDto)
        {
            return new AdminLogin
            {
                UserName = adminLoginDto.UserName,
                Password = adminLoginDto.Password,
            };
        }
    }
}
