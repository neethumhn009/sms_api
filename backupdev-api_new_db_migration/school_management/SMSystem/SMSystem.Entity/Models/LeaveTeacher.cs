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
    public class LeaveTeacher
    {
        [Key]
        public int LeaveTeacherId { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]

        public Leavetype Leavetype { get; set; }
        public string? LeaveCategory { get; set; }
     
        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }
        public string? Documents { get; set; }
        public string TeacherId { get; set; }
      /*  public int StudentId { get; set; }*/
      /*  public string ParentId { get; set; }*/

        public LeaveStatus leaveStatus { get; set; }
        ////Navigation property
        public Teacher Teacher { get; set; }
        public int SchoolId { get; set; }
        //Navigation Property
        public School School { get; set; }


    }
}
