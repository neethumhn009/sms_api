using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentFeeAssignmentRuleDTO
{
    public class StudentFeeAssignmentRuleRequestDto
    {
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public string FeeAssignmentRuleName { get; set; } = null!;
        public FeeAssignmentRule AssignmentRule { get; set; }
        public int? FeeCategoryId { get; set; }
        public FeeAssignmentApplicable AssignmentApplicable { get; set; }
        public string? DisplayMessage { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
        public List<StudentFeeAssignmentRuleStudentDto>? Students { get; set; } = new List<StudentFeeAssignmentRuleStudentDto>();
        public List<StudentFeeAssignmentRuleClassDto>? Classes { get; set; } = new List<StudentFeeAssignmentRuleClassDto>();
        public List<StudentFeeAssignmentRuleStreamDto>? Streams { get; set; } = new List<StudentFeeAssignmentRuleStreamDto>();
        public List<StudentFeeAssignmentRuleStageDto>? Stages { get; set; } = new List<StudentFeeAssignmentRuleStageDto>();
        public List<StudentFeeAssignmentRulePeriodDto>? Periods { get; set; } = new List<StudentFeeAssignmentRulePeriodDto>();
        public List<StudentFeeAssignmentRuleAdjustDto>? Adjustments { get; set; } = new List<StudentFeeAssignmentRuleAdjustDto>();
        public List<StudentFeeAssignmentRuleFineDto>? Fines { get; set; } = new List<StudentFeeAssignmentRuleFineDto>();
    }
    public class StudentFeeAssignmentRuleStudentDto
    {
        public int StudentId { get; set; }
    }
    public class StudentFeeAssignmentRuleClassDto
    {
        public int ClassId { get; set; }
    }
    public class StudentFeeAssignmentRuleStreamDto
    {
        public int StreamId { get; set; }
    }
 
    public class StudentFeeAssignmentRuleStageDto
    {
        public int AcademicStageId { get; set; }
    }

    public class StudentFeeAssignmentRulePeriodDto
    {
        public int? TermId { get; set; }
        public int? Year {  get; set; }
        public FeeMonth? Month { get; set; }
        public decimal? Amount { get; set; }
        public int? AdjustTypeId { get; set; }
        public int? GracePeriod { get; set; }
        public DateOnly? DueDate { get; set; }
    }

    public class StudentFeeAssignmentRuleAdjustDto
    {
        public int AdjustId { get; set; }
    }

    public class StudentFeeAssignmentRuleFineDto
    {
        public int FineId { get; set; }
    }
}
