using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcStudentProgressResultRemark
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [ForeignKey("Teacher")]
        public string TeacherId { get; set; }

        [ForeignKey("Class")]
        public int ClassId { get; set; }

        [Required]
        public string RemarkText { get; set; } = null!;

        [ForeignKey("Division")]
        public int DivisionId { get; set; }

        public int AcademicYear { get; set; }

        [ForeignKey("SpcTemplate")]
        public int TemplateId { get; set; }

        public bool IsDeleted { get; set; } = false;

        public virtual Division? Division { get; set; }
        public virtual SpcTemplate? SpcTemplate { get; set; }
        public virtual Class? Class { get; set; }
        public virtual Applicationuser? Teacher { get; set; }
        public virtual Student? Student { get; set; }

        public virtual ICollection<SpcStudentProgressResultPublication>? SpcStudentProgressResultPublications { get; set; }

    }
}

