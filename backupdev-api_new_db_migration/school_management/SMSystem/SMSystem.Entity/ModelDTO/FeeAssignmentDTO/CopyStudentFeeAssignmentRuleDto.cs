namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class CopyStudentFeeAssignmentRuleDto
    {
        public int SourceAcademicYearId { get; set; }
        public int TargetAcademicYearId { get; set; }
        public List<int> RuleIds { get; set; } = new();
    }
}
