using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO
{
    public class GetStudentHomeworkDetails
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int? ClassId { get; set; }
        public int? DivisionId { get; set; }
        public int? RollNo {  get; set; }
        public DateOnly? DOB {  get; set; }
        public string Address {  get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public int HomeworkId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public TeacherHomeworkStatus Status { get; set; }
        public TeacherHomeWorkReviewStatus ReviewStatus { get; set; }
        public string? TeacherRemark { get; set; }
    }
}
