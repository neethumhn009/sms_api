using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO
{
    public class UpdateReviewStatusDTO
    {
        public int HomeworkId { get; set; }
        public int StudentId { get; set; }
        public TeacherHomeWorkReviewStatus ReviewStatus { get; set; }
        public string Remark { get; set; } = string.Empty;
        public string TeacherId { get; set; }
    }

}
