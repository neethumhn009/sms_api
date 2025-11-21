using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class Teacherdepartment
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Teacher")]
        public string TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        [ForeignKey("department")]
        public int departmentId { get; set; }
        public virtual Department department { get; set; }
    }
}
