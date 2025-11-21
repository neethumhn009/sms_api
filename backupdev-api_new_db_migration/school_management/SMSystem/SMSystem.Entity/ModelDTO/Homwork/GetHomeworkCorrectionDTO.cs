using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Homwork
{
    public class GetHomeworkCorrectionDTO
    {
        public string? TeacherId { get; set; } = null!;
        public string? TeacherName { get; set; } = null!;
        public int HWCorectionId { get; set; }
        public string SubmittedFileName { get; set; } = null!;
        public int? StudentId { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = null!;
        public HWStatusEnum Status { get; set; }
        public string? Remarks { get; set; }
        public Reviewstatus? Reviewstatus { get; set; }
        public int HomeworkId { get; set; }       
        public string StudentName { get; set; } = null!;
        public int? RollNo { get; set; }
        public DateTime SubmittedAt { get; set; }
        //public string Description { get; set; } = null!;
        //public int classId { get; set; }
        //public string ClassName { get; set; } = null!;
        //public int DivisionId { get; set; }
        //public string DivisionName { get; set; } = null!;
    }
}
