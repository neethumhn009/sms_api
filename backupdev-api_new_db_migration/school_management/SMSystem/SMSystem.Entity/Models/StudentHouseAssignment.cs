using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    [Table("StudentHouseAssignments")]
    public class StudentHouseAssignment
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        [ForeignKey("House")]
        public int HouseId { get; set; }
        public DateTime AssignedDate { get; set; }
        public bool IsDeleted { get; set; }
        public virtual Student? Student { get; set; }
        public virtual House? House { get; set; }

    }
}