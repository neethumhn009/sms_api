using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcClassTemplate
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("SpcTemplate")]
        public int TemplateId { get; set; }

        [ForeignKey("Class")]
        public int? ClassId { get; set; }

        [ForeignKey("AcademicYear")]
        public int? AcademicYearId { get; set; }

        public virtual SpcTemplate? SpcTemplate { get; set; }
        public virtual AcademicYear? AcademicYear { get; set; }
        public virtual Class? Class { get; set; }

    }
}
