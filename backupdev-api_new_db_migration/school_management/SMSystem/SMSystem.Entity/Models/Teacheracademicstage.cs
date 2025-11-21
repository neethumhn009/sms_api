using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Teacheracademicstage
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Teacher")]
        public string TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        [ForeignKey("AcademicsStage")]
        public int AcademicstageId { get; set; }
        public virtual AcademicsStage AcademicsStage { get; set; }
    }
}
