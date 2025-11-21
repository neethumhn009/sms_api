using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Homwork
{
    public class NotSubmittedStudnetsDTO
    {
        public int HomeworkId { get; set; }
        public int? StudentId { get; set; }
        public int? RollNo { get; set; }
        public string StudentName { get; set; } = null!;
        public int? ClassId { get; set; }
        public string? ClassName { get; set; } = null!;
        public int? DivisionId { get; set; }
        public string? DivisionName { get; set; } = null!;
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; } = null!;
        public string DescriptionText { get; set; } = null!;
        public string DescriptionFileName { get; set; } = null!;
        public DateOnly DueDate { get; set; }
        public HWStatusEnum Status { get; set; }
        public string? Remarks { get; set; }


    }
}
