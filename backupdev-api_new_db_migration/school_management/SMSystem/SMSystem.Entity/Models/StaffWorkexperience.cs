using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class StaffWorkexperience : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Institute { get; set; }

        [Required]
        public DateOnly StartDate { get; set; }
        [Required]
        public DateOnly EndDate { get; set; }
        public string? ExperienceDocumentString { get; set; }
        [Required]
        public string? ExperienceFilePath { get; set; }
        public string? FileFormat { get; set; }
        [ForeignKey("Staff")]
        public required int UserId { get; set; }
        public virtual Staff? Staff { get; set; }
    }
}
