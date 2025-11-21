using DocumentFormat.OpenXml.Bibliography;
using Humanizer;
using SMSystem.Entity.ModelDTO.caretakerdto;
using SMSystem.Entity.ModelDTO.DriverManagementDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using System;

namespace SMSystem.Services.Mappers
{
    public static class DriverManagementMapper
    {
        public static GetDriverManagementDTO ToGetDriverManagementDTO(this Applicationuser driver)
        {
            var assignBus = driver.DriverAssignFleets?.FirstOrDefault();
            var busRoute = driver.BusRoutes?.FirstOrDefault();
            var caretaker = assignBus?.Caretaker;
            return new GetDriverManagementDTO
            {
                DriverId = driver.Id,
                //DriverCode = driver.DriverCode,
                EmployeeId = driver.StaffId,
                FirstName = driver.FirstName,
                MiddelName = driver.MiddleName,
                LastName = driver.LastName,
                Gender = driver.Gender,
                //LicenseNumber = driver.LicenseNumber,
                //LicenseExpireDate = driver.LicenseExpireDate,
                Email = driver.Email,
                //Experience = driver.Experience,
                DateOfBirth = driver.DOB,
                ProfileImageName = "Uploads/profile/" + driver.ProfileImageName,
                Address = driver.Address,
                Mobile = driver.PhoneNumber,
                SchoolId = driver.SchoolId,
                //licenseDocuments = driver.licenseDocuments ?? string.Empty,
                //IdCard = driver.IdCard ?? string.Empty,
                Status = driver.Status,
                BusDetails = assignBus == null ? null : new busdetailsdriver
                {
                    BusId = driver.DriverAssignFleets.FirstOrDefault()?.BusId ?? 0,
                    BusNumber = assignBus.Bus?.vehicleNumber ?? string.Empty,
                    AssignFleetId = driver.DriverAssignFleets.FirstOrDefault()?.AssignFleetId ?? 0,
                    BusImage = assignBus.Bus?.BusImageName ?? string.Empty,
                    CaretakerId = assignBus.CaretakerId,
                    CaretakerName = caretaker == null
                ? string.Empty
                : $"{caretaker.FirstName ?? string.Empty} {caretaker.MiddleName ?? string.Empty} {caretaker.LastName ?? string.Empty}".Trim(),
                    CaretakerImage = caretaker?.ProfileImageName ?? string.Empty,
                    CaretakerPhoneNumber = caretaker?.PhoneNumber ?? string.Empty,

                    Routes = busRoute == null ? null : new BusRouteDto
                    {
                        RouteId = busRoute.RouteId,
                        RouteCode = busRoute.RouteNo,
                        RouteName = busRoute.RouteName
                    }
                }
            };
        }

        public static Applicationuser ToDriverManagement(this CreateDriverManagementDTO driverManagementDTO)
        {
            return new Applicationuser
            {
                //DriverCode = driverManagementDTO.DriverCode,
                FirstName = driverManagementDTO.FirstName,
                MiddleName = driverManagementDTO.MiddelName,
                LastName = driverManagementDTO.LastName,
                Gender = driverManagementDTO.Gender,
                //LicenseNumber = driverManagementDTO.LicenseNumber,
                //LicenseExpireDate = driverManagementDTO.LicenseExpireDate,
                Email = driverManagementDTO.Email,
                //Experience = driverManagementDTO.Experience,
                DOB = driverManagementDTO.DateOfBirth,
                Address = driverManagementDTO.Address,
                Mobile = driverManagementDTO.Mobile,
                SchoolId = driverManagementDTO.SchoolId,
                ProfileImageFile = driverManagementDTO.ProfileImageFile,
                //Status = Enum.Parse<UserStatus>(driverManagementDTO.Status, true),
            };
        }

        public static Applicationuser ToUpdateDriverManagement(this UpdateDriverDto driverManagementDTO)
        {
            return new Applicationuser
            {
                //DriverCode = driverManagementDTO.DriverCode,
                FirstName = driverManagementDTO.FirstName,
                MiddleName = driverManagementDTO.MiddelName,
                LastName = driverManagementDTO.LastName,
                Gender = driverManagementDTO.Gender,
                //LicenseNumber = driverManagementDTO.LicenseNumber,
                //Experience = driverManagementDTO.Experience,
                DOB = driverManagementDTO.DateOfBirth,
                Address = driverManagementDTO.Address,
                //LicenseExpireDate = driverManagementDTO.LicenseExpireDate,
                Mobile = driverManagementDTO.Mobile,
                SchoolId = driverManagementDTO.SchoolId,
                ProfileImageFile = driverManagementDTO.ProfileImageFile,
                Status = driverManagementDTO.Status,
            };
        }

        public static GetDriverstatusManagementDTO ToGetDriverstatusManagementDTO(this Applicationuser driver)
        {
            return new GetDriverstatusManagementDTO
            {
                DriverId = driver.Id,
                //DriverCode = driver.DriverCode,
                FirstName = driver.FirstName,
                MiddelName = driver.MiddleName,
                LastName = driver.LastName,
                Gender = driver.Gender,
                //LicenseNumber = driver.LicenseNumber,
                //LicenseExpireDate = driver.LicenseExpireDate,
                Email = driver.Email,
                //Experience = driver.Experience,
                DateOfBirth = driver.DOB,
                ProfileImageName = driver.ProfileImageName,
                Address = driver.Address,
                Mobile = driver.Mobile,
                SchoolId = driver.SchoolId,
                //licenseDocuments = driver.licenseDocuments ?? string.Empty,
                //IdCard = driver.IdCard ?? string.Empty,
                Status = driver.Status.ToString(),
            };
        }
    }
}