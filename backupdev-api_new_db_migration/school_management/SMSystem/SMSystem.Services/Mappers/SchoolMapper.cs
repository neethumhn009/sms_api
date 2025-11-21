using SMSystem.Entity.ModelDTO.SchoolDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Mappers
{
    public static class SchoolMapper
    {
        public static GetSchoolDTO ToGetSchool(this School schoolModel)
        {
            return new GetSchoolDTO
            {
                Id = schoolModel.Id,
               
                SchoolName = schoolModel.SchoolName,
                Email = schoolModel.Email,
                PhoneNumber = schoolModel.MobileNumber,
                Address = schoolModel.Address,
                City = schoolModel.City,
                State = schoolModel.State,
                Weekends = schoolModel.Weekends,
                country=schoolModel.country,
                PinCode=schoolModel.PinCode,
                AdmissionNumberPrefix = schoolModel.AdmissionNumberPrefix,
                NumberOfDigit = schoolModel.NumberOfDigit ?? 0,
                AdmissionStartingNumber = schoolModel.AdmissionStartingNumber ?? 0,

                TeacherPrefix = schoolModel.TeacherPrefix,
                StudentPrefix = schoolModel.StudentPrefix,
                StaffPrefix = schoolModel.StaffPrefix,
                StudentStartingNumber = schoolModel.StudentStartingNumber,
                TeacherStartingNumber = schoolModel.TeacherStartingNumber,
                StaffStartingNumber = schoolModel.StaffStartingNumber,
                Logo = schoolModel.Logo,
                Latitude = schoolModel.Latitude,
                Longitude = schoolModel.Longitude,
                GeoMethod = schoolModel.GeoMethod,
                currentenrollment = schoolModel.currentenrollment,
                studentcapacity = schoolModel.studentcapacity,
                Numberofteachers = schoolModel.Numberofteachers,
                schoolfound = schoolModel.schoolfound,
                schooltype = schoolModel.schooltype,
                principalname = schoolModel.principalname,
                principallastname = schoolModel.principallastname,
                principalEmail = schoolModel.principalEmail,
                principalphone = schoolModel.principalphone,
                curriculum = schoolModel.curriculum,
                lowestgradeoffered = schoolModel.lowestgradeoffered,
                highestgradeoffered = schoolModel.highestgradeoffered,
                
                schoolwebsite = schoolModel.schoolwebsite,

            };
        }
        public static School ToCreateSchool(this CreateSchoolDto schoolModel)
        {
            return new School
            {

                SchoolName = schoolModel.SchoolName,
                Email = schoolModel.Email,
                MobileNumber = schoolModel.PhoneNumber,
                currentenrollment=schoolModel.currentenrollment,
                studentcapacity=schoolModel.studentcapacity,
                Numberofteachers=schoolModel.Numberofteachers,
                schoolfound=schoolModel.schoolfound,
                schooltype=schoolModel.schooltype,
                country=schoolModel.country,
                City=schoolModel.City,
                State=schoolModel.State,
                Address=schoolModel.Address,
                PinCode=schoolModel.PinCode,
                principalname=schoolModel.principalname,
                principallastname=schoolModel.principallastname,
                principalEmail=schoolModel.principalEmail,
                principalphone=schoolModel.principalphone,
                curriculum=schoolModel.curriculum,
                AdmissionNumberPrefix=schoolModel.AdmissionNumberPrefix,
                AdmissionStartingNumber=schoolModel.AdmissionStartingNumber,
                StudentPrefix=schoolModel.StudentPrefix,
                TeacherPrefix=schoolModel.TeacherPrefix,
                StaffPrefix=schoolModel.StaffPrefix,
                StaffStartingNumber=schoolModel.StaffStartingNumber,
                TeacherStartingNumber=schoolModel.TeacherStartingNumber,
                StudentStartingNumber=schoolModel.StudentStartingNumber,
                NumberOfDigit=schoolModel.NumberOfDigit,
                GeoMethod=schoolModel.GeoMethod,
                Latitude=schoolModel.Latitude,
                Longitude=schoolModel.Longitude,
                lowestgradeoffered=schoolModel.lowestgradeoffered,
                highestgradeoffered=schoolModel.highestgradeoffered,
                Weekends=schoolModel.Weekends,
                schoolwebsite=schoolModel.schoolwebsite,
                

            };
        }
        public static School ToUpdateSchool(this UpdateSchoolDto schoolModel)
        {
            return new School
            {
                
                SchoolName = schoolModel.SchoolName,
                Email = schoolModel.Email,
                MobileNumber = schoolModel.PhoneNumber,
                Address = schoolModel.Address,
                PinCode = schoolModel.PinCode,
                City = schoolModel.City,
                State = schoolModel.State,
                Weekends = schoolModel.Weekends,
                currentenrollment = schoolModel.currentenrollment,
                studentcapacity = schoolModel.studentcapacity,
                Numberofteachers = schoolModel.Numberofteachers,
                schoolfound = schoolModel.schoolfound,
                schooltype = schoolModel.schooltype,
                country = schoolModel.country,
                NumberOfDigit = schoolModel.NumberOfDigit ?? 0,
                AdmissionNumberPrefix = schoolModel.AdmissionNumberPrefix,
                AdmissionStartingNumber = schoolModel.AdmissionStartingNumber ?? 0,
                TeacherPrefix = schoolModel.TeacherPrefix,
                StudentPrefix = schoolModel.StudentPrefix,
                StaffPrefix = schoolModel.StaffPrefix,
                StudentStartingNumber = schoolModel.StudentStartingNumber,
                TeacherStartingNumber = schoolModel.TeacherStartingNumber,
                StaffStartingNumber = schoolModel.StaffStartingNumber,
                Latitude = schoolModel.Latitude,
                Longitude = schoolModel.Longitude,
                GeoMethod = schoolModel.GeoMethod,
                principalname = schoolModel.principalname,
                principallastname = schoolModel.principallastname,
                principalEmail = schoolModel.principalEmail,
                principalphone = schoolModel.principalphone,
                curriculum = schoolModel.curriculum,
                lowestgradeoffered = schoolModel.lowestgradeoffered,
                highestgradeoffered = schoolModel.highestgradeoffered,
                
                schoolwebsite = schoolModel.schoolwebsite,
            };
        }
    }
}
