namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class AssignStudentsToRuleRequestDto
    {
        public List<RuleStudentAssignmentRequestDto> Assignments { get; set; } = new List<RuleStudentAssignmentRequestDto>();
    }
    public class RuleStudentAssignmentRequestDto
    {
        public int RuleId { get; set; }
        public List<int> StudentIds { get; set; } = new List<int>();
    }
}
