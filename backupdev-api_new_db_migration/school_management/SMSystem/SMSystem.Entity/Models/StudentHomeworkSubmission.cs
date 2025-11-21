using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
    public class StudentHomeworkSubmission
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student Student { get; set; }

        [ForeignKey("TeacherHomeWork")]
        public int HomeworkId { get; set; }
        public TeacherHomeWork Homework { get; set; }

        public TeacherHomeworkStatus Status { get; set; }  // Enum stored as int
        public TeacherHomeWorkReviewStatus ReviewStatus { get; set; } // Enum stored as int
        public string? TeacherRemark { get; set; }

        public string? TeacherId { get; set; }
    }
}
