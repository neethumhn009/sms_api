using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.Admin.AdminResponse
{
    public class AdminResponse
    {
        public bool IsSuccessfulRegistration { get; set; }
        public IEnumerable<String>? Errors { get; set; }
    }
}
