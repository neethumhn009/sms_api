using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.PickupPointDTO
{
    public class CreateBoardingPointDTO
    {
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "PickupPoint Name is required.")]
        public string BoardingPointName { get; set; }

        public string LocationDescription { get; set; }

        [Required(ErrorMessage = "State is required.")]
        public string State { get; set; }

        [Required(ErrorMessage = "District is required.")]
        public string District { get; set; }

        [Required(ErrorMessage = "Pincode is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be 6 digits.")]
        public string Pincode { get; set; }

        [Required(ErrorMessage = "GeoMethod is required.")]
        public string GeoMethod { get; set; }

        [Required(ErrorMessage = "Coordinates are required.")]
        public string Coordinates { get; set; }
    }
}
