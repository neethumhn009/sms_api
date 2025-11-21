using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
    [Table("Holidays", Schema = "adm")]
    public class Holiday : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string HolidayId { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string HolidayName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public HolidayType Type { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public virtual School School { get; set; }
    }
}