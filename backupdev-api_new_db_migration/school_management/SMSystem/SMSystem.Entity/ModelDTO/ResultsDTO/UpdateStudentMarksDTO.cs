using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class UpdateStudentMarksDTO
    {
        public int StudentId { get; set; }
        public int ResultId { get; set; }
        public string Marks { get; set; }
    }
}
