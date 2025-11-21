using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Homwork
{
    public class CreateHomeworkCorrectionDTO
    {
       
        public int StudentId { get; set; }
        public IFormFile? SubmittedFile { get; set; } = null!;
        public int HomeworkId { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string Description { get; set; } = null!;
        public submitmode submitmode { get; set; }



    }

}
