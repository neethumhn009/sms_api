using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TransportAttendanceDTO
{
    public class GetTransportAttendanceDTO
    {
        public int attendanceId { get; set; }
        public DateOnly Attendancedate { get; set; }
        public Boolean AttendanceStatus { get; set; } = true;
        public string studentName { get; set; }
        public int? RollNo { get; set; }
        public int studentid { get; set; }
        public string className { get; set; }
        public int classid { get; set; }
        public int divisionid { get; set; }
        public string divisionName { get; set; }
        public int BusId { get; set; }
        public int RouteId { get; set; }
        public string RouteName { get; set; }
        public int PickupId { get; set; }
        public string LocationName { get; set; }



    }
}
