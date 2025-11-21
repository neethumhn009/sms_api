using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentTransportationDTO
{
    public class UpdateStudentTransportDTO
    {
        public int StudentId { get; set; }
        public int AssignedPickupPointId { get; set; }
        public int BusRouteId { get; set; }
    }
}
