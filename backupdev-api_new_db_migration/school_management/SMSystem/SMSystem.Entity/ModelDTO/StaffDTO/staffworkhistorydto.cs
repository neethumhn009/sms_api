using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StaffDTO
{
   public class staffworkhistorydto
    {
        [Required]
        public int staffId { get; set; }
        [Required]
        public string? workdetails { get; set; }
        [Required]
        public DateOnly? Assigneddate { get; set; }
        public TimeOnly? AssignedTime { get; set; }
        public int schoolId { get; set; }
    }
}
