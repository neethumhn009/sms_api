using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LeaveDTO
{
    public class Studentleavedto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int? RollNo { get; set; }
        public List<GetleavestudentDTO> Leaves { get; set; } = new List<GetleavestudentDTO>();
    }
    public class GetleavestudentDTO
    {
        public int LeaveId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]

        public Leavetype Leavetype { get; set; }
        public string? LeaveCategory { get; set; }
        //public string? Other { get; set; }
        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }
        //public int studentId { get; set; }
        //public string? Documents { get; set; }

        public LeaveStatus leaveStatus { get; set; }


    }
}
