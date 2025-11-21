using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class Subjectstream
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Subject")]
       public int SubjectId { get; set; }
        public virtual Subject Subject { get; set; }
        [ForeignKey("StreamSchool")]
        public int streamId { get; set; }
        public virtual StreamSchool StreamSchool { get; set; }
    }
}
