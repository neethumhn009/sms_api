using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class TeacherHomeWork
    {
        public int Id { get; set; }
        public string TeacherId { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string? AttachFile { get; set; } // File path or URL
        public DateTime DueDate { get; set; }
        public Class Class { get; set; }
        public Division Division { get; set; }
    }
}
