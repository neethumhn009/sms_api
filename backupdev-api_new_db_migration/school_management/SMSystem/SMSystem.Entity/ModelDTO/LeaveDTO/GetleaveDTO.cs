using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LeaveDTO
{
    public class GetleaveDTO
    {
        public int schoolId { get; set; }
        public int academicyearId { get; set; }

        public int LeaveId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]

        public Leavetype Leavetype { get; set; }
        public string? LeaveCategory { get; set; }
        public string? Other { get; set; }
        public DateOnly StartDate { get; set; }
        
        public DateOnly EndDate { get; set; }
        public int studentId { get; set; }
        public string? Documents { get; set; }

        


    }
}
