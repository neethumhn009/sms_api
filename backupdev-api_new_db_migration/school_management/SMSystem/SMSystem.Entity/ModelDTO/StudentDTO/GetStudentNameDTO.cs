namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class GetStudentNameDTO
    {
        public string? StudentCodePrefix { get; set; }
        public string? StudentCodeNumber { get; set; }
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = null!;
    }
}
