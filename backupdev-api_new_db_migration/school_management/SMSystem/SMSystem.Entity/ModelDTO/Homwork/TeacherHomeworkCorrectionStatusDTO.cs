using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Homwork
{
    public class TeacherHomeworkCorrectionStatusDTO
    {
        public HWStatusEnum Status { get; set; }
        public string? Remarks { get; set; }
    }
}
