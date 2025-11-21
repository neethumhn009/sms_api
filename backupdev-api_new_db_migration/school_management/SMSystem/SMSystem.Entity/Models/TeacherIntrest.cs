using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class TeacherIntrest : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? TeacherId { get; set; }
        public Teacher Teacher { get; set; }

    }
}
