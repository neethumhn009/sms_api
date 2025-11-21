using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LeaveDTO
{
    public class teacherleavedto
    {

        public string TeacherId { get; set; }
        public string TeacherName { get; set; }
        public int? ClassId { get; set; }
        public string ClassName { get; set; }
        public int? DivisionId { get; set; }
        public string DivisionName { get; set; }
        public string AcademicYear { get; set; } // Include Academic Year
        public string SchoolName { get; set; }
        public int SchoolId { get; set; }

        public List<GetstudentleaveDTO> StudentLeaveDetails { get; set; }
         }
  
}
