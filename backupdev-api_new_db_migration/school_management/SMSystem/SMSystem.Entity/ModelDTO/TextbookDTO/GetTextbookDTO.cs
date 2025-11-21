using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TextbookDTO
{
    public class GetTextbookDTO
    {
        public int TextbookId { get; set; }
        public string TextbookName { get; set; }
        public string Author { get; set; }
        public int ClassId { get; set; }
        public string? ClassName { get; set; }
        public int DivisionId { get; set; }
        public string? DivisionName { get; set; }
        public int SchoolId { get; set; }

        public string Thumbnail { get; set; }
        public string File { get; set; }
    }
}
