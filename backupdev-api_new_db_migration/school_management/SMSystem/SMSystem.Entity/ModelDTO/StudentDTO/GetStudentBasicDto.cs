using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class GetStudentBasicDto
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = null!;
        public int? RollNo { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string? AdmissionNumber { get; set; }
        public string? ClassName { get; set; }
        public string? DivisionName { get; set; }
        public string Gender { get; set; } = null!;
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        //public string? FatherPhone { get; set; }
        //public string? MotherPhone { get; set; }
        //public string? GuardianPhone { get; set; }
    }

}
