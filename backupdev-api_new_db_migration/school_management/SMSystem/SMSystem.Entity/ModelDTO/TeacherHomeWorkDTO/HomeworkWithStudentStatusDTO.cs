using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.Homwork;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO
{
    public class HomeworkWithStudentStatusDTO
    {
        public int HomeworkId { get; set; }
        public List<StudentHomeworkDTO> Students { get; set; } = new List<StudentHomeworkDTO>();
    }
    public class StudentHomeworkDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public TeacherHomeworkStatus Status { get; set; }  // Now using integer-based enum
        public TeacherHomeWorkReviewStatus ReviewStatus { get; set; } // Now using integer-based enum
        public string? TeacherRemark { get; set; }
    }
}
