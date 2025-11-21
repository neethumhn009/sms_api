using SMSystem.Entity.ModelDTO.DriverManagementDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.caretakerdto
{
    public class Getcaretakerdto
    {
        public string Id { get; set; }
        public string? caretakerId { get; set; }
        public string Name { get; set; }
        public string? MiddelName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? dob { get; set; }
        public string Address { get; set; }
        public Gender? Gender { get; set; }
        public string VoteIdNumber { get; set; }

        public string? Contact { get; set; }
        public string? VoterIdCard { get; set; }
        public string? ProfileImageName { get; set; }
        public int SchoolId { get; set; }
        public int? academicyearId { get; set; }
        public UserStatus Status { get; set; }
        public BusDetailsDTO BusDetails { get; set; }
    }
    public class BusDetailsDTO
    {
        public int BusId { get; set; }
        public string BusNumber { get; set; }
        public int AssignFleetId { get; set; }
        public BusRouteDto? Routes { get; set; }
    }
    public class Getstatuscaretakerdto
    {
        public string? caretakerId { get; set; }
        public string Name { get; set; }
        public string? MiddelName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? dob { get; set; }
        public string Address { get; set; }
        public Gender? Gender { get; set; }
        public string VoteIdNumber { get; set; }

        public string? Contact { get; set; }
        public string? VoterIdCard { get; set; }
        public string? ProfileImageName { get; set; }
        public int SchoolId { get; set; }
        public int? academicyearId { get; set; }
        public UserStatus Status { get; set; }

    }
}

