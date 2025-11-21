using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class DirectReports
    {
        [Key]
        public int Id { get; set; }
        public Guid? UserId { get; set; }
        public Guid? AdminId { get; set; }
        [ForeignKey("Department")]
        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }
        [ForeignKey("Designation")]
        public int? DesignationId { get; set; }
        public virtual Designation? Designation { get; set; }
    }
}