using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class StudentResultSubmission
    {
        [Key]
        public int SubmissionId { get; set; }
        [ForeignKey("Class")]
        public int classId { get; set; }
        public virtual Class? classes { get; set; }

        [ForeignKey("Division")]
        public int divisionId { get; set; }
        public virtual Division? division { get; set; }

        [ForeignKey("ExamTimeTable")]
        public int ExamId { get; set; }
        public virtual ExamTimeTable? exams { get; set; }
        [ForeignKey("AcademicYear")]
        public int AcademicYearId { get; set; }
        public virtual AcademicYear? Academic { get; set; }

        public DateTime SubmissionDate { get; set; }
        public bool IsSubmitted { get; set; }
    }
}
