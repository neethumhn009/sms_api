
namespace SMSystem.Entity.Models
{
    public class AcademicBackground
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        
        //navigation property
        public Student Student { get; set; }
        public string OtherInterest { get; set; } = string.Empty;
        public ICollection<ExtraCurricular> ExtraCurriculars { get; set; } // many to many relationship
        public ICollection<Skill> Skills { get; set; } // many to many relationship

        public ICollection<Sport> Sports { get; set; } // many to many relationship

    }
}
