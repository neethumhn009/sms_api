using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Examdivision
    {

        [Key]
        public int examdivisionId { get; set; }
        public int? DivisionId { get; set; }
        public Division divisions { get; set; }
        public int examid { get; set; }
        public ExamTimeTable examtimetable { get; set; }
    }
}
