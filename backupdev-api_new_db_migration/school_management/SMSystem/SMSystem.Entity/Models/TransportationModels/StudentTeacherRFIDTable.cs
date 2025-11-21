using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SMSystem.Entity.Models.TransportationModels
{
    [Table("StudentTeacherRfidTable", Schema = "Transportation")]
    [Index(nameof(RFID), IsUnique = true)]
    public class StudentTeacherRfidTable : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(12)]
        public long RFID { get; set; }

        public string? PersonId { get; set; } // StudentId or TeacherId based on PersonType
        public PersonType PersonType { get; set; } // student or staff
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public virtual School? School { get; set; }
        public bool IsDeleted { get; set; }
        public bool Status { get; set; } = true;
    }

    public enum PersonType
    {
        Student,
        Staff
    }
}