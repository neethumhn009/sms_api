using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SurveyDto
{
    public class CreateSurveyDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int SchoolId { get; set; }
    }
}
