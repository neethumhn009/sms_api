using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class StudentDetailsDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int? RollNo { get; set; }
    //    public int ClassId { get; set; }
    //    public string ClassName { get; set; }
    //    public int DivisionId { get; set; }
    //    public string DivisionName { get; set; }
    }
    public class ClassDivisionWithStudentsDTO
    {
        public int? ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public int? DivisionId { get; set; }
        public string DivisionName { get; set; } = string.Empty;
        public List<StudentDetailsDTO> Students { get; set; } = new List<StudentDetailsDTO>();
    }
    public class resultSubjectDTO
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
    }
}
