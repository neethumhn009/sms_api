using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class TeacherSkills : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? TeacherId { get; set; }
        public Teacher Teacher { get; set; }

    }
}
