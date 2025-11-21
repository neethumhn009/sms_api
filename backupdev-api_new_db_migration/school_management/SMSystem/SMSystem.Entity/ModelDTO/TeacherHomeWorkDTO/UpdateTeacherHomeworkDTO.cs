using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO
{
    public class UpdateTeacherHomeworkDTO
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IFormFile? AttachFile { get; set; }
        public DateTime DueDate { get; set; }
    }
}
