using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.ModelDTO.StudentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO
{
    public class AttendanceDTO
    {   public int schoolId { get; set; }
        public int academicyearId { get;set; }  
        public int classid { get; set; }
        public int divisionid { get; set; }
        [NoFutureDate]
        public DateOnly Attendancedate { get; set; }
        
        public List<StudentAttendanceDTO>? studentData { get; set; } = new List<StudentAttendanceDTO>();

    }
    public class StudentAttendanceDTO
    {
        public bool AttendanceStatus { get; set; }
        public int studentid { get; set; }
      
      

    }
}
