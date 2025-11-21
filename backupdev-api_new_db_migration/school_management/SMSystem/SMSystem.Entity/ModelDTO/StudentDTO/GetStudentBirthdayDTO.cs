using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.DivisionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class GetStudentBirthdayDTO
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ProfileImageName { get; set; }
        public GetClassDTO Class { get; set; }
        public GetDivisionDTO Division { get; set; }
        public DateOnly? dob { get; set; }
    }
}
