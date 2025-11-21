using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignTeacherDTO
{
    public class GetStudentClassTeacherDto
    {
        public string Id { get; set; }
        public string? ClassTeacherName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

    }
}
