using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models.Shared;


namespace SMSystem.Entity.ModelDTO.RouteBoardingPoint
{
    public class CreateRouteBoardingPointDTO
    {
        [Required]
        public int RouteId { get; set; }
        public BoardingType location { get; set; }
        [Required]
        public int BoardingPointId { get; set; }
    }
}
