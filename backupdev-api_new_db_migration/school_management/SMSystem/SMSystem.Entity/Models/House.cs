using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    [Table("Houses")]
    public class House:BaseTimeEntry
    {

        [Key]
        public int Id { get; set; }
        public required string HouseName { get; set; }
        public required string HouseColor { get; set; }
        
        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;

        public virtual School? School { get; set; }
        public virtual ICollection<StudentHouseAssignment>? StudentHouseAssignment { get; set; }

    }
}