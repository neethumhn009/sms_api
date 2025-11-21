using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SMSystem.Entity.Models
{
    public class Attendance
    {
        [Key]
        public int attendanceId { get; set; }
        [ForeignKey("Attendancelog")]
        public int? AttendancelogId { get; set; }
        public Attendancelog Attendancelog { get; set; } = null!;

        public Boolean AttendanceStatus { get; set; } = true;
        [ForeignKey("Student")]
        public int studentid { get; set; }
       
        //public int? classid { get; set; }
        //public int? divisionid { get; set; }
        //public int schoolId { get; set; }
        //public int? academicyearId { get; set; }

        //Navigation property

        public Student students { get; set; }=null!;
        //public Class Classes { get; set; }=null!;

        //public Division Divisions { get; set; } = null!;
        //public School school { get; set; } 
        //public AcademicYear academicyear { get; set; }
    }
}
