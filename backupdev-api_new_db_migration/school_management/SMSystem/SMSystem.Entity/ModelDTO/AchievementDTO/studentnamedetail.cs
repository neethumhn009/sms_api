using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AchievementDTO
{
    public class studentnamedetail
    {
        public string Admissionprefix { get; set; }
        public string Admissionnumber { get; set; }
        public string Studentcodeprefix { get; set; }
        public string Studentcodenumber { get; set; }
        public int? classid { get; set; }
        public string classname { get; set; }
        public int ?divid { get; set; }
        public string divisionname { get; set; }

    }
}
