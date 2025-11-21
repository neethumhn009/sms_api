using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.AllocateTeacherDTO
{
    public class AllocateTeacherBulkPOSTDto
    {
        [Required]
        public List<AllocateTeacherPOSTDto> Allocations { get; set; } = new();
    }
    public class TeacherAllocationCountDTO
    {
        public int NumberOfClasses { get; set; }
        public int NumberOfSubjects { get; set; }
    }

}
