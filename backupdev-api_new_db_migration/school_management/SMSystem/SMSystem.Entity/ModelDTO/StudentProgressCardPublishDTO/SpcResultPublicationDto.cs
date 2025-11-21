using DocumentFormat.OpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentProgressCardPublishDTO
{
    public class SpcResultPublicationDto
    {
        public int Id { get; set; }
        public string ParentId { get; set; } = null!;
        public int StudentId {  get; set; }
        public int? CognitiveResultId { get; set; }
        public int? CompetencyResultId { get; set; }
        public int? RemarkResultId { get; set; }
        public DateTime PublishedAt { get; set; }
    }
}
