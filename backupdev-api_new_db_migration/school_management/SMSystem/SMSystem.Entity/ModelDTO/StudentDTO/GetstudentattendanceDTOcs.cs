using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class GetstudentattendanceDTOcs
    {
        public int StudentId { get; set; }

        public string FirstName { get; set; } = null!;
        public int RollNo { get; set; }
    }
}
