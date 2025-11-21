namespace SMSystem.Entity.ModelDTO.AllocateTeacherDTO
{
    public class AllocationClassDto
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
        public int? AcademicStageId { get; set; } 
        public string? AcademicStageName { get; set; }
        public List<AllocationSubjectDto> Subjects { get; set; }
        
        public int? RequiredPeriodsPerWeek { get; set; }

        public bool IsActive { get; set; }

        public bool IsUnpaid { get; set; }
    }
}
