namespace SMSystem.Entity.ModelDTO.TeacherDTO
{
    public class GetTeacherWorkExperienceDto
    {
        public int ExperienceId {get;set;}
        public string Institute { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; } // Nullable for ongoing roles
        public string FileFormat { get; set; } = null!;
        public string ExperienceDocumentString { get; set; }
        


    }
}
