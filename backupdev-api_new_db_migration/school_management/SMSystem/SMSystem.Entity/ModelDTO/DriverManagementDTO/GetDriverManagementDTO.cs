using Microsoft.AspNetCore.Http;
using SMSystem.Entity.ModelDTO.caretakerdto;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.DriverManagementDTO
{
    public class GetDriverManagementDTO
    {
        public string? DriverId { get; set; }
        public string? DriverCode { get; set; }
        public string? EmployeeId { get; set; }
        public string FirstName { get; set; } = null!;
        public string? MiddelName { get; set; }
        public string LastName { get; set; } = null!;
        public Gender? Gender { get; set; }
        public string LicenseNumber { get; set; }
        public DateOnly? LicenseExpireDate { get; set; }
        public string? Email { get; set; } = string.Empty;
        public decimal? Experience { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? ProfileImageName { get; set; }
        public string? licenseDocuments { get; set; }
        public string? IdCard { get; set; }

        //Contact Details
        public string? Address { get; set; } = string.Empty;

        //public string? City { get; set; } = string.Empty;
        //public string? State { get; set; } = string.Empty;
        //public int? Pincode { get; set; }
        public string? Mobile { get; set; }
        //public string? AlternativeMobile { get; set; } = string.Empty;

        public UserStatus Status { get; set; }
        public int SchoolId { get; set; }
        public busdetailsdriver BusDetails { get; set; }
    }
        public class busdetailsdriver
        {
            public int BusId { get; set; }
            public string? BusNumber { get; set; }
            public int AssignFleetId { get; set; }
            public string? BusImage { get; set; }
            public string? CaretakerId { get; set; }
            public string? CaretakerName { get;set; }
            public string? CaretakerImage { get; set; }
            public string? CaretakerPhoneNumber { get; set; }
            public BusRouteDto Routes{ get; set; } 
        }
    public class BusRouteDto
    {
        public int RouteId { get; set; }
        public string RouteCode { get; set; }
        public string? RouteName { get; set; }
    }
    public class GetDriverstatusManagementDTO
    {
        public string? DriverId { get; set; }
        public string? DriverCode { get; set; }

        public string FirstName { get; set; } = null!;
        public string? MiddelName { get; set; }
        public string LastName { get; set; } = null!;
        public Gender? Gender { get; set; }
        public string LicenseNumber { get; set; }
        public DateOnly LicenseExpireDate { get; set; }
        public string? Email { get; set; } = string.Empty;
        public decimal? Experience { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? ProfileImageName { get; set; }
        public string? licenseDocuments { get; set; }
        public string? IdCard { get; set; }

        //Contact Details
        public string? Address { get; set; } = string.Empty;

        //public string? City { get; set; } = string.Empty;
        //public string? State { get; set; } = string.Empty;
        //public int? Pincode { get; set; }
        public string? Mobile { get; set; }
        //public string? AlternativeMobile { get; set; } = string.Empty;

        public string Status { get; set; }
        public int SchoolId { get; set; }
        
    }

}

