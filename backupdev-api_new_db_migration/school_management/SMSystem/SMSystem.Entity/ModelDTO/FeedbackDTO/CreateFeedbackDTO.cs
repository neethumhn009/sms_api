using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeedbackDTO
{
    public class CreateFeedbackDTO
    {
        public string Comment { get; set; }
        public int Rating { get; set; }
        public int SurveyId { get; set; }
    }
}
