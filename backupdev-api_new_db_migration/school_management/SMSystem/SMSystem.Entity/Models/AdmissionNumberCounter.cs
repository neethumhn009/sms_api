using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class AdmissionNumberCounter
    {
        [Key]
        public int Id { get; set; }
        public required long LastAdmissionNumber { get; set; }

        [ForeignKey("School")]
        public int SchoolId { get; set; }

        public School? School { get; set; }
    }
}
