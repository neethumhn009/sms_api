using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SMSystem.Entity.Models
{
  public  class attendancesstaff
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("attendancestafflog")]
        public int? stafflogId { get; set; }
        public attendancestafflog attendancestafflog { get; set; } = null!;

        public Boolean AttendanceStatus { get; set; } = true;
        [ForeignKey("Staff")]
        public int staffid { get; set; }
        public virtual Staff staff { get; set; }
    }
}
