using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        public string? departmentId { get; set; }
        public string? DepartmentName { get; set; }
        [ForeignKey("School")]
        public int schoolId { get; set; }
        public virtual School School { get; set; }
        public ICollection<Subject> Subject { get; set; }
        public virtual ICollection<Teacherdepartment> Teacherdepartment { get; set; }
    }
}
