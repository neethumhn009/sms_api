using DocumentFormat.OpenXml.VariantTypes;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeAssignmentRule : BaseEntity
    {
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public required string FeeAssignmentRuleName { get; set;}
        public FeeAssignmentRule AssignmentRule { get; set;}
        public int? FeeCategoryId { get; set; }
        public FeeAssignmentApplicable AssignmentApplicable { get; set; }
        public bool Publish {  get; set; }
        public DateOnly? PublishDate { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
        public string? DisplayMessage { get; set; }
        public bool IsTeacherMarked { get; set; } = false;

        [ForeignKey(nameof(SchoolId))]
        public virtual School School { get; set; }
        [ForeignKey(nameof(AcademicYearId))]
        public virtual AcademicYear AcademicYear { get; set; }
        [ForeignKey(nameof(FeeCategoryId))]
        public virtual FeeCategory FeeCategory { get; set; }
        public virtual ICollection<StudentFeeAssignmentRuleAdjust> StudentFeeAssignmentRuleAdjusts { get; set; }
    = new List<StudentFeeAssignmentRuleAdjust>();
        public virtual ICollection<StudentFeeAssignmentRuleFine> StudentFeeAssignmentRuleFines { get; set; }
            = new List<StudentFeeAssignmentRuleFine>();
        public virtual ICollection<StudentFeeAssignmentRuleClass> StudentFeeAssignmentRuleClasses { get; set; }
            = new List<StudentFeeAssignmentRuleClass>();
        public virtual ICollection<StudentFeeAssignmentRuleStream> StudentFeeAssignmentRuleStreams { get; set; }
            = new List<StudentFeeAssignmentRuleStream>();
        public virtual ICollection<StudentFeeAssignmentRuleStage> StudentFeeAssignmentRuleStages { get; set; }
            = new List<StudentFeeAssignmentRuleStage>();
        public virtual ICollection<StudentFeeAssignmentRuleStudent> StudentFeeAssignmentRuleStudents { get; set; }
            = new List<StudentFeeAssignmentRuleStudent>();
        public virtual ICollection<StudentFeeAssignmentRulePeriod> StudentFeeAssignmentRulePeriods { get; set; }
            = new List<StudentFeeAssignmentRulePeriod>();
    }
}
