using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BookDTO
{
  public class BookGetDTO
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public decimal BookPrice { get; set; }
        public string? Genre { get; set; }
        public int TotalCount { get; set; }
        public int AvailableCount { get; set; }
        public bool Status { get; set; }
        public int Year { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
    }

}
