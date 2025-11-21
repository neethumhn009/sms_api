using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentRFIDDTO
{
    public class CreateStudentRFIDDTO
    {
        public int SchoolId { get; set; }
        public int StudentId { get; set; }
        public string StudentRFIDNumber { get; set; }
    }
}
