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
    public class SpcStudentProgressResultCognitive
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }

        public string? TeacherId { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }

        public int AcademicYear { get; set; }

        public bool IsDeleted { get; set; } = false;


        [ForeignKey(nameof(TeacherId))]
        public virtual Applicationuser Teacher { get; set; }

        [ForeignKey("ClassId")]
        public virtual Class? Class { get; set; }

        [ForeignKey("DivisionId")]
        public virtual Division? Division { get; set; }

        public virtual Student? Student { get; set; }

        public virtual ICollection<SpcStudentProgressResultCognitiveEntry>? SpcStudentProgressResultCognitiveEntries { get; set; }

        public virtual ICollection<SpcStudentProgressResultPublication>? SpcStudentProgressResultPublications { get; set; }

        
    }
}

