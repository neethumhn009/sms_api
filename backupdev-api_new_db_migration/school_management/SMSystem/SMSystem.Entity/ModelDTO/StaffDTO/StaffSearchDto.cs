using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StaffDTO
{
    public class StaffSearchDto
    {
        public string? Name { get; set; }
        public int? StaffId { get; set; }
        public string? Designation { get; set; }
        public string? MobileNo { get; set; }
        public string? Email { get; set; }
    }
}
