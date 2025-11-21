using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcStudentProgressResultCognitiveEntry
    {
        [Key]
        public int Id { get; set; }
        public int ResultId { get; set; }
        public int ItemId { get; set; }
        public int LevelId { get; set; }

        [ForeignKey("ResultId")]
        public virtual SpcStudentProgressResultCognitive? StudentProgressResultCognitive { get; set; }
        [ForeignKey("ItemId")]
        public virtual SpcCognitiveSectionItem? SpcCognitiveSectionItem { get; set; }

        [ForeignKey("LevelId")]
        public virtual SpcCognitivePerformanceLevel? SpcCognitivePerformanceLevel { get; set; }

    }
}
