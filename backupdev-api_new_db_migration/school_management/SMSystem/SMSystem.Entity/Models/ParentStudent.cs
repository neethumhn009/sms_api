using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class ParentStudent
    {
        public string ParentId { get; set; } = null!;
        public Parent Parent { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }

    }
}
