using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace SMSystem.Entity.ModelDTO.ParentChatDTO
{
    public class ParentChatDTO
    {
        public string ParentId { get; set; }
        public string TeacherId { get; set; }

        public string? Content { get; set; }
        public IFormFile? Attachment { get; set; }
    }
}
