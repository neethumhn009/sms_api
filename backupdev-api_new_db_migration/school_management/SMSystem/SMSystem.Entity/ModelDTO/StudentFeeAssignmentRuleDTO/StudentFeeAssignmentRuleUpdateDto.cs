using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentFeeAssignmentRuleDTO
{
    public class StudentFeeAssignmentRuleUpdateDto
    {
        public int Id { get; set; }  // Required for update
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public string FeeAssignmentRuleName { get; set; } = null!;
        public FeeAssignmentRule AssignmentRule { get; set; }
        public int? FeeCategoryId { get; set; }
        public FeeAssignmentApplicable AssignmentApplicable { get; set; }
        public DateOnly? PublishDate { get; set; }
        public string? Remarks { get; set; }
        public string? DisplayMessage { get; set; }
        public bool IsActive { get; set; }

        // Nested child collections
        public List<StudentFeeAssignmentRuleStudentUpdateDto>? Students { get; set; } = new();
        public List<StudentFeeAssignmentRuleClassUpdateDto>? Classes { get; set; } = new();
        public List<StudentFeeAssignmentRuleStreamUpdateDto>? Streams { get; set; } = new();
        public List<StudentFeeAssignmentRuleStageUpdateDto>? Stages { get; set; } = new();
        public List<StudentFeeAssignmentRulePeriodUpdateDto>? Periods { get; set; } = new();
        public List<StudentFeeAssignmentRuleAdjustUpdateDto>? Adjustments { get; set; } = new();
        public List<StudentFeeAssignmentRuleFineUpdateDto>? Fines { get; set; } = new();
    }

    public class StudentFeeAssignmentRuleStudentUpdateDto
    {
        public int? Id { get; set; }  // null = new, existing = update and delete 
        public int StudentId { get; set; }
    }

    public class StudentFeeAssignmentRuleClassUpdateDto
    {
        public int? Id { get; set; }
        public int ClassId { get; set; }
    }
    public class StudentFeeAssignmentRuleStreamUpdateDto
    {
        public int? Id { get; set; }
        public int StreamId { get; set; }
    }
    
    public class StudentFeeAssignmentRuleStageUpdateDto
    {
        public int? Id { get; set; }
        public int AcademicStageId { get; set; }
    }

    public class StudentFeeAssignmentRulePeriodUpdateDto
    {
        public int? Id { get; set; }
        public int? TermId { get; set; }
        public int? Year { get; set; }
        public FeeMonth? Month { get; set; }
        public decimal? Amount { get; set; }
        public int? AdjustTypeId { get; set; }
        public int? GracePeriod { get; set; }
        public DateOnly? DueDate { get; set; }
        public DateOnly? OverDueDate { get; set; }
    }

    public class StudentFeeAssignmentRuleAdjustUpdateDto
    {
        public int? Id { get; set; }
        public int AdjustId { get; set; }
    }

    public class StudentFeeAssignmentRuleFineUpdateDto
    {
        public int? Id { get; set; }
        public int FineId { get; set; }
    }
}
