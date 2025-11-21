using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class Academicclass
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("AcademicsStage")]
        public int levelId { get; set; }
        public virtual AcademicsStage AcademicsStage { get; set; }
        [ForeignKey("classes")]
        public int classId { get; set; }
        public virtual Class classes { get; set; }
    }
}
