using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class ClassAndSubject
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Class")]
        public int ClassId { get; set; }

        [ForeignKey("Subject")]
        public int SubjectId { get; set; }

        public int? WorkHours { get; set; }
        public Class? Class { get; set; } 

        public Subject? Subject { get; set; } 

    }
}
