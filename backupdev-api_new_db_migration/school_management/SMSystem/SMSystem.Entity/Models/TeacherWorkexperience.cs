using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class TeacherWorkexperience : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Institute { get; set; }

        [Required]
        public DateOnly StartDate { get; set; }
        [Required]
        public DateOnly EndDate { get; set; }

        // [Required]
        public string? ExperienceDocumentString { get; set; }

        [Required]
        public string? ExperienceFilePath { get; set; }
        public string? FileFormat { get; set; }
        [ForeignKey("Teacher")]
        public required string UserId { get; set; }
        public virtual Teacher? Teacher { get; set; }
    }
}
