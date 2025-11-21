using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class GradeMark
    {
        [Key]
        public int GradeId { get; set; }
        public string GradeName { get; set; }
        public int PercentageFrom { get; set; }
        public int PercentageUpto { get; set; }
        public int? GradePoint { get; set; }
        public string Description { get; set; }
        [ForeignKey("School")]
        public int? schoolid { get; set; }
        public virtual School School { get; set; }
        




    }
}
