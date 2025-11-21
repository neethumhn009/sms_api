using SMSystem.Entity.Models.Shared;


namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class GetStudentParentDto
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Qualification { get; set; }
        public string? Profession { get; set; }
        public string? Adharcard { get; set; }
        public string? annualincome { get; set; }

        public RelationShip? RelationShip { get; set; }
        //public string? ProfilePicture { get; set; }
        public bool? isParentLoginRequired { get; set; }

        // For Guardians
        public GuardianType? GuardianType { get; set; }
        public string? GuardianRelation { get; set; }
    }
}
