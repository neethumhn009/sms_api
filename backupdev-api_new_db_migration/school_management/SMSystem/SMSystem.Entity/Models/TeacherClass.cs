using SMSystem.Entity.Security;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class TeacherClass
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Class")]
        public int ClassId { get; set; }

        [ForeignKey("Division")]
        public int DivisionId { get; set; }

        [ForeignKey("Teacher")]

        public string TeacherId { get; set; }

        public int? WorkHours { get; set; }

        public Class Class { get; set; }
        public Division Division { get; set; }
        public Applicationuser Teacher { get; set; }

    }
}
