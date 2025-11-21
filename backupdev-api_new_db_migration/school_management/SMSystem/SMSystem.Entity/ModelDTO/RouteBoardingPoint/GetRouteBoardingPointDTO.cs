using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.RouteBoardingPoint
{
    public class GetRouteBoardingPointDTO
    {
        public int Id { get; set; }
        public int RouteID {  get; set; }
        public string RouteCode { get; set; }
        public string RouteName { get; set; }
        public BoardingType location { get; set; }
        public int BoardingPointID { get; set; }
        public string BoardingPointName { get; set; }
        public string? Coordinates { get; set; }
    }
}
