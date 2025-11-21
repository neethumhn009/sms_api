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
   public class StreamSchool
    {
        [Key]
        public int Id { get; set; }
        public string streamId { get; set; }
        public string streamName { get; set; }
        [ForeignKey("AcademicsStage")]
        public int levelId { get; set; }

        public virtual AcademicsStage AcademicsStage{get;set;}
        [ForeignKey("School")]
        public int? schoolId { get; set; }
        public virtual School School { get; set; }
        public virtual ICollection<Subjectstream> Subjectstreams { get; set; }
        public virtual ICollection<StudentFeeAssignmentRuleStream> StudentFeeAssignmentRuleStream { get; set; }
            = new List<StudentFeeAssignmentRuleStream>();
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
