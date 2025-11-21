
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class ExtraCurricular
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<AcademicBackground> AcademicBackgrounds { get; set; }
        public int schoolId { get; set; }
        public School School { get; set; }

    }
}
