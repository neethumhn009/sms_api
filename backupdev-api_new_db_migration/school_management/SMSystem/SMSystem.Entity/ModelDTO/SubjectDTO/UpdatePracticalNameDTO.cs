using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SubjectDTO
{
    public class UpdatePracticalNameDTO
    {
        public int SubjectId { get; set; }
        public int SchoolId { get; set; }
        public string PracticalName { get; set; } = null!;
    }
}
