using SMSystem.Entity.CustomValidations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StaffattendanceDTO
{
   public class attendancestaffdto
    {
        public int schoolId { get; set; }
        public int academicyearId { get; set; }
      
        [NoFutureDate]
        public DateOnly Attendancedate { get; set; }

        public List<StaffAttendanceDTO>? staffData { get; set; } = new List<StaffAttendanceDTO>();

    }
    public class StaffAttendanceDTO
    {
        public bool AttendanceStatus { get; set; }
        public int staffid { get; set; }



    }
}

