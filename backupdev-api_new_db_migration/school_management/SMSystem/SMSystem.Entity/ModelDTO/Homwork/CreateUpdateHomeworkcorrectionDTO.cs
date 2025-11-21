using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Homwork
{
    public class CreateUpdateHomeworkcorrectionDTO
    {
        public string? TeacherId { get; set; }
        public int HWCorectionId { get; set; }
       
        public HWStatusEnum Status { get; set; }
        public Reviewstatus Reviewstatus { get; set; }

        [StringLength(255, ErrorMessage = "Remarks cannot be longer than 255 characters.")]
        public string? Remarks { get; set; }       

      
    }
}
