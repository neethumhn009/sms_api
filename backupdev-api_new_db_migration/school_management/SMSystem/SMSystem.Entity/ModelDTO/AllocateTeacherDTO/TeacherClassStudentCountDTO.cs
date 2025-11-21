using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AllocateTeacherDTO
{
    public class TeacherClassStudentCountDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
        public int StudentCount { get; set; }
        public bool IsClassTeacher { get; set; }


        public List<SubjectteacherDTO> Subjects { get; set; } = new();
    }
    public class SubjectteacherDTO
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;

        public int SubjectTypeId { get; set; }           // enum int value
        public string SubjectTypeName { get; set; } = ""; // enum string name
    }


}
