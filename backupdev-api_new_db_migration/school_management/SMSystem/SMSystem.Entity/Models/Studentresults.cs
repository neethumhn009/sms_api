using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Studentresults
    {
        [Key] 
        public int Id { get; set; }
        public int resultId { get; set; }
        public int studentid { get; set; }  
        public string? Marks { get; set; }
        public string? WrittenMarks { get; set; }
        public string? PracticalMarks { get; set; }
        public string? InternalMarks { get; set; }
        public string? VivaMarks { get; set; }
        public Teachercomment? Teachercomment { get; set; }
        public resultstatus? resultstatus { get; set; }
        public bool? IsGradebookGenerated { get; set; } = false;
        public string? Grade { get; set; } // Will be auto-calculated

        //Navigation property
        public Result results { get; set; }
        public Student students { get; set; }
        
    }
}
