using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class StudentAttendanceSummaryDTO
    {
        public int TotalStudents { get; set; }
        public int StudentsPresentToday { get; set; }
        public int StudentsAbsentToday { get; set; }
        public double AttendancePercentage { get; set; }
    }
}
