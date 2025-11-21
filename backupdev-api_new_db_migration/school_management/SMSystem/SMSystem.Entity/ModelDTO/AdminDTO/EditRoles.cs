using Microsoft.Build.Framework;
using Microsoft.OpenApi.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.UserDTO
{
    public class EditRoles
    {
        public string RoleId { get; set; }

        
        public string RoleName { get; set; }
        public bool IsSelected { get; set; }
    }
}
