using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BookDTO
{
    public class TeachersBooksDTO
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public int Edition { get; set; } 
        public string? Genre { get; set; }
        public decimal BookPrice { get; set; }
        public bool Status { get; set; }
       
    }
}
