using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models.Shared;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Routing;

namespace SMSystem.Entity.Models
{
    public class RouteBoardingPoint
    {
        [Key]
        public int Id { get; set; }
        public BoardingType BoardingType { get; set; }

        [Required]
        public int RouteId { get; set; }
        public BusRoutes? Route { get; set; }

        [Required]
        public int BoardingPointId { get; set; }
        public BoardingPoint? BoardingPoint { get; set; }
    }
}
