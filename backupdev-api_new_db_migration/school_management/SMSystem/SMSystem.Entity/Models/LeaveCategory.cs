using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class LeaveCategory
    {
        [Key]
        public int categoryId { get; set; }
        public string name { get; set; }
        //public ICollection<Leave> leavecategory { get;set; }

    }
}
