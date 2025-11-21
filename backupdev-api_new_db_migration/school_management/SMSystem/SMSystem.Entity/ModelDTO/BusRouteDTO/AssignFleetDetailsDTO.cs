using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BusRouteDTO
{
    public class AssignFleetDetailsDTO
    {
        public int BusId { get; set; }
        public string? DriverId { get; set; }
        public string DriverName { get; set; } = string.Empty;
        public string? CaretakerId { get; set; }
        public string CaretakerName { get; set; } = string.Empty;
        public int TotalAssignedStudents { get; set; }
        public int RemainingCapacity { get; set; }
    }
}
