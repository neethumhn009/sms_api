using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO
{
    public class StudentHomeworkSubmissionsDTO
    {
        public int Id { get; set; }
        public int HomeworkId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public TeacherHomeworkStatus Status { get; set; }
        public TeacherHomeWorkReviewStatus ReviewStatus { get; set; }
        public string? TeacherRemark { get; set; }
    }
}
