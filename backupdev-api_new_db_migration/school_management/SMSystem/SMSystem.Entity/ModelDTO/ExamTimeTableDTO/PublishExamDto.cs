using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class PublishExamDto
    {
        public string PublishStatus { get; set; }

    }
    public class PublishExamRequest
    {
        public int ClassId { get; set; }
        public int ExamId { get; set; }
        public List<int> RowIds { get; set; }
    }
    public class ExamPublishResponse
    {
        public string Message { get; set; }
        public List<ClassDetailsDTO> ClassDetails { get; set; }
    }


}
