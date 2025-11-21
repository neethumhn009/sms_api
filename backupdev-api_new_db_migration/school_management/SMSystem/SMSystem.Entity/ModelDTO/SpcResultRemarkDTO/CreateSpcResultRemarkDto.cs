using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcResultRemarkDTO
{
    public class CreateSpcResultRemarkDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public string TeacherId { get; set; }

        [Required]
        public int ClassId { get; set; }

        [Required]
        [StringLength(1000)]
        public string RemarkText { get; set; } = null!;

        [Required]
        public int DivisionId { get; set; }

        [Required]
        public int AcademicYear { get; set; }

        [Required]
        public int TemplateId { get; set; }
    }
}
