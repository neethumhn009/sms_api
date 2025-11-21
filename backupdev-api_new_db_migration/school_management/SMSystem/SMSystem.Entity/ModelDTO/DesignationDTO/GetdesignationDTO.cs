using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.DesignationDTO
{
    public class GetdesignationDTO
    {
        public int DesignationId { get; set; }
        public string Name { get; set; }

        public List<GetdesignationroleDTO>? Roles { get; set; }

    }

    public class GetdesignationroleDTO
    {
        public required string RoleId { get; set; }
        public required string RoleName { get; set; }
    }
}
