using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO
{
    public class GetattendanceDTO
    {
        public int attendanceId { get; set; }
        public int schoolId { get; set; }
        public int academicyearId { get; set; }
        public DateOnly Attendancedate { get; set; }
        public Boolean AttendanceStatus { get; set; } = true;
        public string studentName { get; set; }
        public int? RollNo { get; set; }


        public int studentid { get; set; }
        public string className { get; set; }
        public int classid { get; set; }
        public int divisionid { get; set; }
        public string divisionName { get; set; }

      

    }
    public class dateStudentAttendanceDTO
    {
        public int Id { get; set; }
        public int? RollNo { get; set; }
        public string? Name { get; set; } = null!;
        public string? Admissionprefix { get; set; }
        public string? Admissionnumber { get; set; }
        
        public string Status { get; set; } = null!;
    }

    public class AttendanceByDateDTO
    {
        public DateOnly Date { get; set; }
        public List<dateStudentAttendanceDTO> Students { get; set; } = new();
    }
    public class detailAttendanceResponseDTO
    {
        public string Class { get; set; } = null!;
        public string Division { get; set; } = null!;
        public string AcademicyearName { get; set; } = null!;
        public List<AttendanceByDateDTO> Attendance { get; set; } = new();
    }


}
