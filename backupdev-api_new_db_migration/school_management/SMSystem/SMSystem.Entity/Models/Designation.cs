using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Designation
    {
        public int DesignationId { get; set; }
        public string Name { get; set; } = null!;
        public int schoolid { get; set; }
        //Navigation property
        public School School { get; set; }
        public ICollection<Staff> Staffs { get; set; }

    }
}
