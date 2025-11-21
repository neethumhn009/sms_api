using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class ExamClassSchedule
    {
        [Key]
        public int ExamClassScheduleId { get; set; }  // Unique schedule ID

        public int ExamId { get; set; }
      

        public int? ClassId { get; set; }
        

        public int? AcademicYearId { get; set; }
        
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        public bool IsPublished { get; set; }  // New field to track exam publication status
        //public ICollection<Examsubjects> examsubjects { get; set; }




    }
}

