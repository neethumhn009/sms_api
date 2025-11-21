
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class Skill
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<AcademicBackground> AcademicBackgrounds { get; set; }
        public int SchoolId { get; set; }
        //Navigation Property
        public School School { get; set; }
    }
}
