using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentDTO
{
    public class ParentstudentdetailDTO
    {
        public int StudentId { get; set; }
        public string studentname { get; set; }
        public string? StudentGender { get; set; }
        public string? StudentEmail { get; set; }
        public string? ParentId { get; set; }
        public string? TeacherId { get; set; }
        public bool IsParentLoginRequired { get; set; }
        public int? RollNo { get; set; }
        public string? ProfileImageName { get; set; }
        public int AcademicYearId { get; set; }

        public DateOnly? AcademicYearStartDate { get; set; }
        public DateOnly? AcademicYearEndDate { get; set; }
        //public int SchoolId { get; set; }
        public int? SchoolId { get; set; }
        public string? SchoolName { get; set; }          // ✅ New
        public string? SchoolAddress { get; set; }       // ✅ New
        public string? SchoolPhoneNumber { get; set; }
        public string AdmissionNumber { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string ClassName { get; set; }
        public int? ClassId { get; set; }
        public string DivisionName { get; set; }
        public int? DivisionId { get; set; }
        public string ClassTeacherName { get; set; } // Class Teacher's Name
        public string? SchoolLogo { get; set; } // ✅ NEW
        public string? ParentPhoneNumber { get; set; }
    }
}
