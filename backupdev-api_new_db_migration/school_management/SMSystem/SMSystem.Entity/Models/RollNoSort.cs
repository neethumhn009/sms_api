using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class RollNoSort
    {
        [Key]
        public int Id { get; set; }

        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int AcademicYearId { get; set; }

        public string SortOption { get; set; } = "default";

        public DateTime AssignedOn { get; set; } = DateTime.Now;
    }
}
