using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    //public class DriverManagement
    //{
        //[Key]
        //public int DriverId { get; set; }
        //public string? DriverCode { get; set; }
        //public string FirstName { get; set; } = null!;
        //public string? MiddelName { get; set; }
        //public string LastName { get; set; } = null!;
        //public Gender Gender { get; set; }
        //public string LicenseNumber { get; set; }
        //public DateOnly LicenseExpireDate { get; set; }
        //public string? Email { get; set; } = string.Empty;
        //public decimal? Experience { get; set; }

        //public DateOnly DateOfBirth { get; set; }
        //public string? ProfileImageName { get; set; }
        //[NotMapped]
        //public IFormFile? ProfileImageFile { get; set; }
        //public string? licenseDocuments { get; set; }
        //public string? IdCard { get; set; }

        ////Contact Details
        //public string? Address { get; set; } = string.Empty;

        //[StringLength(255, ErrorMessage = "City cannot be longer than 255 characters.")]
        //public string? City { get; set; } = string.Empty;

        //[StringLength(255, ErrorMessage = "State cannot be longer than 255 characters.")]
        //public string? State { get; set; } = string.Empty;

        //[Range(10000, 99999, ErrorMessage = "Zipcode must be a 5-digit number.")]
        //public int? Pincode { get; set; }
        //[Phone(ErrorMessage = "Invalid mobile number")]
        //public string? Mobile { get; set; }

        //[Phone(ErrorMessage = "Invalid mobile number")]
        //public string? AlternativeMobile { get; set; } = string.Empty;

        //[ForeignKey("School")]
        //public int SchoolId { get; set; }
        //public School School { get; set; }
        //[ForeignKey("VehicleManagement")]
        //public int? busId { get; set; }
        //public string Status { get; set; }
        //[ForeignKey("User")]
        //public string? UserId { get; set; }
        //public Applicationuser User { get; set; }
        //public VehicleManagement VehicleManagement { get; set; }
        //public ICollection<BusRoutes> BusRoutes { get; set; } = null!;
        //public ICollection<AssignFleet> AssignBuses { get; set; }
        //public virtual ICollection<Busdelay> Busdelay { get; set; }


    //}
}
