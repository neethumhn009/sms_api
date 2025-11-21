using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.promotiondto
{
    public class Addpromotiondto
    {
        public List<StudentPromotionInfo> Students { get; set; } = new List<StudentPromotionInfo>();
        public int FromAcademicYear { get; set; }
        public int FromClassId { get; set; }
        public int FromDivisionId { get; set; }
        public int ToAcademicYear { get; set; }
        public int ToClassId { get; set; }
        //public int ToDivisionId { get; set; }
    }
    public class StudentPromotionInfo
    {
        public int StudentId { get; set; }
        public int ToDivisionId { get; set; }
    }

}
