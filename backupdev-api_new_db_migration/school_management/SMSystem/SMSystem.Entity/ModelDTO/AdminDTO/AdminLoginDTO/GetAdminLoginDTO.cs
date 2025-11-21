using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.UserDTO.AdminLoginDTO
{
    public class GetAdminLoginDTO
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
    public class GetAdminDTO
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public int SchoolId { get; set; }
    }

}
