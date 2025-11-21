using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentFeeAssignmentRuleDTO
{
    public class StudentFeeAssignmentRuleResponseDto
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public string? School {  get; set; }
        public int AcademicYearId { get; set; }
        public string AcademicYear { get; set; }
        public string FeeAssignmentRuleName { get; set; } = string.Empty;
        public FeeAssignmentRule AssignmentRule { get; set; }
        public string Assignment{ get; set; }
        public int? FeeCategoryId { get; set; }
        public string? FeeCategory { get; set; }
        public FeeCategoryType? FeeCategoryType { get; set; }
        public string? CategoryType { get; set; }
        public FeeAssignmentApplicable AssignmentApplicable { get; set; }
        public string Applicable { get; set; }
        public DateOnly? PublishDate { get; set; }
        public bool IsPublish {  get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
        public bool IsTeacherMarked { get; set; }
        public string? DisplayMessage {  get; set; }
        public List<StudentFeeAssignmentRuleAdjustResponseDto> Adjustments { get; set; } = new();
        public List<StudentFeeAssignmentRuleFineResponseDto> Fines { get; set; } = new();
        public List<StudentFeeAssignmentRuleStageResponseDto> Stages { get; set; } = new();
        public List<StudentFeeAssignmentRulePeriodResponseDto> Periods { get; set; } = new();
        public List<StudentFeeAssignmentRuleClassResponseDto> Classes { get; set; } = new();
        public List<StudentFeeAssignmentRuleStreamResponseDto> Streams { get; set; } = new();
        public List<StudentFeeAssignmentRuleStudentResponseDto> Students { get; set; } = new();

    }


    public class StudentFeeAssignmentRuleAdjustResponseDto
    {
        public int Id { get; set; }
        public int AdjustId { get; set; }
        public string? AdjustmentName { get; set; }
        public FeeAdjustType? AdjustmentType { get; set; }
        public string? Type { get; set; }
    }

    public class StudentFeeAssignmentRuleFineResponseDto
    {
        public int Id { get; set; }
        public int FineId { get; set; }
        public string? FineName { get; set; }  
    }

    public class StudentFeeAssignmentRuleStageResponseDto
    {
        public int Id { get; set; }
        public int AcademicStageId { get; set; }
        public string? StageName { get; set; }  
    }

    public class StudentFeeAssignmentRulePeriodResponseDto
    {
        public int Id { get; set; }
        public int? TermId { get; set; }
        public string? TermName { get; set; }  
        public int? Year { get; set; }
        public FeeMonth? Month { get; set; }
        public string? FeeMonth { get; set; }
        public decimal? Amount { get; set; }
        public int? GracePeriod { get; set; }
        public DateOnly? DueDate { get; set; }
        public DateOnly? OverDueDate { get; set; }
        public int? AdjustTypeId { get; set; }
        public string? AdjustmentTypeName { get; set; } = string.Empty;

    }

    public class StudentFeeAssignmentRuleClassResponseDto
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string? ClassName { get; set; } 
    }
    public class StudentFeeAssignmentRuleStreamResponseDto
    {
        public int Id { get; set; }
        public int StreamId { get; set; }
        public string? StreamName { get; set; }
        public string? LevelName { get; set; }
    }
    public class StudentFeeAssignmentRuleStudentResponseDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
    }
}
