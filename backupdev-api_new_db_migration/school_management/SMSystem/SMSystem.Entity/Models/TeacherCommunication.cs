using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class TeacherCommunication
    {
        [Key]
        public int CommunicationId { get; set; }
        public string Reply { get; set; }
        public string TeacherId { get; set; }
        public string ParentId { get; set; }
        public Parent Parent { get; set; }
        public Teacher Teacher { get; set; }
    }
}
