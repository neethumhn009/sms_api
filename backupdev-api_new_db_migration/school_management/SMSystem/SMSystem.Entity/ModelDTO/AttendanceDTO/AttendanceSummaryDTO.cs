using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO
{
    public class AttendanceSummaryDTO
    {
        public int TotalStudents { get; set; }
        public int PresentStudents { get; set; }
        public int AbsentStudents { get; set; }
        public double AttendancePercentage { get; set; }
        public int? ClassId { get; set; }
        public int? DivisionId { get; set; }
    }
    public class AttendancePercentageDTO
    {
        public string ClassName { get; set; }
        public string DivisionName { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int AcademicYearId { get; set; }
        public double PresentPercentage { get; set; }
        public double AbsentPercentage { get; set; }
    }

}
