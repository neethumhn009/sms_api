using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO
{
    public class TeacherHomeWorkDTO
    {

        public string TeacherId { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public IFormFile? AttachFile { get; set; } // File upload
        public DateTime DueDate { get; set; }
    }
}
