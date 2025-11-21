using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.UserDTO
{
    public class LoginDTO
    {
        [Required]
        public string EmailorPhone { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public string? DeviceId { get; set; }
        public string? RoleContext { get; set; }

    }
}
