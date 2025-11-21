using SMSystem.Entity.Models.LibraryManagement;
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
    public class AssignTeacher : BaseTimeEntry
    {
        [Key]
        public int assign_teacherId { get; set; }
        public int class_id { get; set; }

        public int div_id { get; set; }
        public string teacher_id { get; set; }
        public int SchoolId { get; set; }

        [ForeignKey("AcademicsStage")]
        public int? AcademicStageId { get; set; }
        
        //Navigation Property
        public Class Class { get; set; } = null!;
        public Division division { get; set; } = null!;
        public Applicationuser teacher { get; set; } = null!;
        public School School { get; set; }

        public virtual AcademicsStage AcademicStage { get; set; }

    }
}
