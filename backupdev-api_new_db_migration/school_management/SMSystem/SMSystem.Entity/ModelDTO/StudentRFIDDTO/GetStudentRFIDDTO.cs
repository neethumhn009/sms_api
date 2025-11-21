using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentRFIDDTO
{
    public class GetStudentRFIDDTO
    {
        public int Id { get; set; }
        public int? SchoolId { get; set; }
        public int StudentId { get; set; }
        public string StudentRFIDNumber { get; set; }
    }
}
