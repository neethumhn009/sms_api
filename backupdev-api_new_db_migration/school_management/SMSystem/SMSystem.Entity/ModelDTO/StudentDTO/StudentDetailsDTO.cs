using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
   public class StudentDetailsDTO
    {
        public string FullName { get; set; }
        public string? AdmissionPrefix { get; set; }
        public string? Admissionnumber { get; set; }
        public int classid { get; set; }
        public string? ClassName { get; set; }
        public int divisionid { get; set; }
        public string? DivisionName { get; set; }
        public Gender? Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? state { get; set; }
        public string? city { get; set; }
        public int? pincode { get; set; }
        public string? Mobile { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? ProfileImageName { get; set; }


    }
}
