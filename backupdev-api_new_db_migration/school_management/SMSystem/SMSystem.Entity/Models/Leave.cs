using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Leave
    {
        [Key]
       public int LeaveId {  get; set; }
        public int SchoolId { get; set; }
        public int academicyearId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Leavetype Leavetype { get; set; }
      public string? LeaveCategory { get; set; }
      public string? other { get; set; }
       public DateOnly StartDate { get; set; }
      
        public DateOnly EndDate { get; set; }
        public string? Documents { get; set; }
        public int studentId { get; set; }

        public LeaveStatus leaveStatus { get; set; } 
        ////Navigation property
        public Student student { get; set; }
        public School school { get; set; }
        public AcademicYear academicyear { get; set; }
        
      

    }
}
