using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Sport
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<AcademicBackground> AcademicBackgrounds { get; set; }
        public int SchoolId { get; set; }
        //Navigation Property
        public School School { get; set; }
    }
}
