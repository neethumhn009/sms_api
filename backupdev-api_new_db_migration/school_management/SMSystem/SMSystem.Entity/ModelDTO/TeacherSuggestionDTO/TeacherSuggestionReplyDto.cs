using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TeacherSuggestionDTO
{
    public class TeacherSuggestionReplyDto
    {
        public int SuggestionId { get; set; }
        [Required]
        public string Reply { get; set; }

    }
}
