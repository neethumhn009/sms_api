using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BoardingDTO
{
    public class BoardingPointSearchDTO
    {
        public int BoardingPointId { get; set; }
        public int SchoolId { get; set; }
        public string BoardingPointName { get; set; }
        public string LocationDescription { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string Pincode { get; set; }
        public string GeoLocations { get; set; }
        public string MarkedLocation { get; set; }
        public string CurrentLocation { get; set; }
    }
}
