using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class ExamCategory
    {
        [Key]
        public int Id { get; set; }
        public string Examcategory { get; set; }
        public int SchoolId { get; set; }
       public School school { get; set; }
        //public ICollection<ExamTimeTable> ExamTimeTable { get; set; }
    }
}
