using SMSystem.Entity.ModelDTO.caretakerdto;
using SMSystem.Entity.ModelDTO.DriverManagementDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class CaretakerMapper
    {
        public static Applicationuser Tocreatecaretaker(this Createcaretaker createcaretaker)
        {
            return new Applicationuser
            {
                FirstName = createcaretaker.Name,
                MiddleName = createcaretaker.MiddelName,
                LastName = createcaretaker.LastName,
                DOB = createcaretaker.dob,
                Address = createcaretaker.Address,
                PhoneNumber = createcaretaker.Contact,
                //VoteIdNumber = createcaretaker.VoteIdNumber,
                SchoolId = createcaretaker.SchoolId,
                //academicyearId = createcaretaker.academicyearId,
                Gender = createcaretaker.Gender,
                ProfileImageFile = createcaretaker.ProfileImageFile,
                Id = createcaretaker.caretakerId,

                Status = createcaretaker.Status,

            };
        }
        public static Getcaretakerdto ToGetcaretakerdto(this Applicationuser caretaker)
        {
            var assignBus = caretaker.CaretakerAssignFleets?.FirstOrDefault();
            var busRoute = caretaker.BusRoutes?.FirstOrDefault();
            return new Getcaretakerdto
            {
                caretakerId = caretaker.Id,
                Name = caretaker.FirstName,
                MiddelName = caretaker.MiddleName,
                LastName = caretaker.LastName,
                dob = caretaker.DOB,
                Address = caretaker.Address,
                Contact = caretaker.PhoneNumber,
                //VoteIdNumber = caretaker.VoteIdNumber,

                SchoolId = caretaker.SchoolId,
                //academicyearId = caretaker.academicyearId,
                Gender = caretaker.Gender,
                ProfileImageName = caretaker.ProfileImageName ?? string.Empty,
                //VoterIdCard = caretaker.VoterIdCard ?? string.Empty,
                Status = caretaker.Status,
                BusDetails = assignBus == null ? null : new BusDetailsDTO
                {
                    BusId = caretaker.CaretakerAssignFleets.FirstOrDefault()?.BusId ?? 0,
                    BusNumber = assignBus.Bus?.vehicleNumber ?? string.Empty,
                    // Default to 0 if no bus is assigned
                    AssignFleetId = caretaker.CaretakerAssignFleets.FirstOrDefault()?.AssignFleetId ?? 0 ,// Default to 0 if no AssignFleet exists

                    Routes = busRoute == null ? null : new BusRouteDto
                    {
                        RouteId = busRoute.RouteId,
                        RouteCode = busRoute.RouteNo,
                        RouteName = busRoute.RouteName
                    }
                }
            };
        }
        public static Getstatuscaretakerdto ToGetstatuscaretakerdto(this Applicationuser caretaker)
        {
            var assignBus = caretaker.CaretakerAssignFleets?.FirstOrDefault();
            return new Getstatuscaretakerdto
            {
                caretakerId = caretaker.Id,
                Name = caretaker.FirstName,
                MiddelName = caretaker.MiddleName,
                LastName = caretaker.LastName,
                dob = caretaker.DOB,
                Address = caretaker.Address,
                Contact = caretaker.PhoneNumber,
                //VoteIdNumber = caretaker.VoteIdNumber,

                SchoolId = caretaker.SchoolId,
                //academicyearId = caretaker.academicyearId,
                Gender = caretaker.Gender,
                ProfileImageName = caretaker.ProfileImageName ?? string.Empty,
                //VoterIdCard = caretaker.VoterIdCard ?? string.Empty,
                Status = caretaker.Status,
            };
        }
    }
}