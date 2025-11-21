using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO
{
    public class AttendanceMonthRequestDTO
    {
        public int schoolId { get; set; }
        public int academicyearId { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
         public int Month { get; set; } // Month as an integer (1 for January, 2 for February, etc.)
        public int Year { get; set; }  // Year as an integer
    }
}
