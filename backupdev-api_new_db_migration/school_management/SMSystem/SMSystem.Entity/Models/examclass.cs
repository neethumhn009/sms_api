using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class examclass
    {
        [Key]
        public int ExamClassId { get; set; }
        public int ExamId { get; set; }
        //public ExamTimeTable ExamTimeTable { get; set; }
        public int ClassId { get; set; }
        //public Class Class { get; set; }
        
    }
}
