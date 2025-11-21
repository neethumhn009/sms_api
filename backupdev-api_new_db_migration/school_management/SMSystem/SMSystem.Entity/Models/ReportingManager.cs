using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
    public class ReportingManager
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        public Guid ManagerId { get; set; }
        
        [Required]
        public ManagerType ManagerType { get; set; }

        [Required]
        public Guid AdminId { get; set; }
    }
}