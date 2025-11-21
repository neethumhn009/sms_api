using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Staffworkhistory
    {
        [Key]
        public int Id { get; set; }
        public string? Workdetails { get; set; }
        public DateOnly? Assigneddate { get; set; }
        public TimeOnly? AssignedTime { get; set; }
        [ForeignKey("Staff")]
        public  int staffId { get; set; }
        public virtual Staff? Staff { get; set; }
        public staffstatus staffstatus { get; set; }
        public virtual School School { get; set; }
        public int? SchoolId { get; set; }
    }
}
