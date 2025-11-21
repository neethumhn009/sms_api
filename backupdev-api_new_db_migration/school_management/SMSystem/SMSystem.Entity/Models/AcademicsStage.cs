using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class AcademicsStage
    {
        [Key]
        public int Id { get; set; }
        public string levelId { get; set; }
        public string levelName { get; set; }
        public virtual ICollection<Academicclass> Academicclasses { get; set; }
        [ForeignKey("School")]
        public int? schoolId { get; set; }
        public virtual School School { get; set; }
        public virtual ICollection<StreamSchool> Stream { get; set; }
        public ICollection<Subject> Subject { get; set; }
        public virtual ICollection<Teacheracademicstage> Teacheracademicstage { get; set; }
        public virtual ICollection<StudentFeeAssignmentRuleStage> StudentFeeAssignmentRuleStages { get; set; }
= new List<StudentFeeAssignmentRuleStage>();

    }
}
