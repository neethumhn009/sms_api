using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SMSystem.Entity.ModelDTO.AcademicYearDTO
{
    public class CreateAcademicYearDTO
    {    
        public int SchoolId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int NumberofTerms { get; set; }

        [StringLength(500, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 500 characters.")]
        [DefaultValue("New Academic era")]
        public string Description { get; set; }

        [DefaultValue(false)]
        public bool IsActive { get; set; } = false;

        // Set as Current checkbox - default global filter
        [DefaultValue(false)]
        public bool SetAsCurrent { get; set; } = false;





    }
    public class StudentPromotionHistoryDTO
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int? RollNo { get; set; }
        public int AcademicYear { get; set; }
        public int classid { get; set; }
        public string ClassName { get; set; }
        public int? divisionid { get; set; }
        public string ?DivisionName { get; set; }
    }
    public class PromotionFilterDTO
    {
        public int AcademicYear { get; set; }
        public int ClassId { get; set; }
        public int? DivisionId { get; set; }
        public string? StudentName { get; set; } // optional
    }

}
