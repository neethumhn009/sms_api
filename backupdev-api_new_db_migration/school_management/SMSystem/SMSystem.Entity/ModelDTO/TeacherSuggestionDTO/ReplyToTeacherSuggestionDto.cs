using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TeacherSuggestionDTO
{
    public class ReplyToTeacherSuggestionDto
    {
        public int ReplyId { get; set; }
        public string Reply { get; set; }
        public DateTime CreatedDate { get; set; }   
    }
    public class UpdateFeedbackStatusDTO
    {
        public int Id { get; set; }
        public int Status { get; set; } // We'll validate if this maps to the enum
    }

}
