using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO
{
    public class GetTeacherHomeWorkDTO
    {
        public int Id { get; set; }

        public string TeacherId { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string? AttachFile { get; set; }
        public DateTime DueDate { get; set; }
    }
}
