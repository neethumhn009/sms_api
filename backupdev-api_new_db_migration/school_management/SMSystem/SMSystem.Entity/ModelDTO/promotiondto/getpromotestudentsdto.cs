using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.promotiondto
{
    public class getpromotestudentsdto
    {
        public int StudentId { get; set; }
        public string? AdmissionNumber { get; set; }

        public string FullName { get; set; } = null!;
        public string? Result { get; set; }
      
        public string CurrentClass { get; set; }
        public string CurrentDivision { get; set; }

        public string? PromotedClass { get; set; } // Only if promoted
        public string? PromotedDivision { get; set; }
        public double AttendancePercentage { get; set; }
        public int TargetClassId { get; set; }
        public string TargetClassName { get; set; }
        public int TargetAcademicYearId { get; set; }
        public string TargetAcademicYearRange { get; set; } = string.Empty;
        public int TotalMarks { get; set; }
        public int TotalMaxMarks { get; set; }
        public double Percentage { get; set; }
        public string OverallGrade { get; set; }
        public string Status { get; set; }
    }
    public class PromotionclassDTO
    {
        public int FromAcademicYearId { get; set; }
        public string FromAcademicYearName { get; set; }

        public string CurrentClass { get; set; } = string.Empty;
        public string CurrentDivision { get; set; } = string.Empty;
        public int PromotedClassId { get; set; }

        public string PromotedClass { get; set; } = string.Empty;

        public List<StudentPromotionDetailDTO> Students { get; set; } = new List<StudentPromotionDetailDTO>();
    }
    public class StudentPromotionDetailDTO
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string CurrentClass { get; set; } = "N/A";
        public string CurrentDivision { get; set; } = "N/A";
        public double AttendancePercentage { get; set; }
    }
}
