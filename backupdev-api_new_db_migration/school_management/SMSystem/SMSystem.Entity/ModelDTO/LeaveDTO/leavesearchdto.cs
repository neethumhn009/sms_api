using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LeaveDTO
{
    public class leavesearchdto
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
        public List<GetstudentsearchleaveDTO> Leaves { get; set; } = new List<GetstudentsearchleaveDTO>();
    }
    public class GetstudentsearchleaveDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int? RollNo { get; set; }
        public int LeaveId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]

        public Leavetype Leavetype { get; set; }
        public string? LeaveCategory { get; set; }
        public string? other { get; set; }
        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }
        //public int studentId { get; set; }
        //public string? Documents { get; set; }

        public LeaveStatus leaveStatus { get; set; }


    }
}
    
