using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentSuggestionDTO
{
    public class teacherstudentfeedbackDto
    {
        public int SuggestionId { get; set; }
        public string ParentId { get; set; }
        public string? ParentName { get; set; }
        public string? StudentName { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
