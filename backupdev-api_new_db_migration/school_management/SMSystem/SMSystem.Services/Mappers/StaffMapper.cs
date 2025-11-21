using NuGet.DependencyResolver;
using SMSystem.Entity.ModelDTO.DesignationDTO;
using SMSystem.Entity.ModelDTO.StaffDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class StaffMapper
    {
        public static GetStaffDTO ToGetStaff(this Staff staffdto)
        {
            var DesignationDto = staffdto.StaffDesignation != null ? new GetdesignationDTO
            {
                DesignationId = staffdto.StaffDesignation.DesignationId,
                Name = staffdto.StaffDesignation.Name,
            } : new GetdesignationDTO
            {
                DesignationId = 0,
                Name = "No data found",
            };

            return new GetStaffDTO
            {
                Id = staffdto.Id,
                FirstName = staffdto.FirstName,
                MiddleName = staffdto.MiddleName,
                LastName = staffdto.LastName,
                JobType = staffdto.JobType,
                DOB = staffdto.DOB,
                Email = staffdto.Email,
                Gender = staffdto.Gender,
                DateOfJoin = staffdto.DateOfJoin,
                Address = staffdto.Address,
                City = staffdto.City,
                State = staffdto.State,
                Zipcode = staffdto.ZipCode,
                Mobile = staffdto.PhoneNumber,
                AlternativeMobile = staffdto.AlternatePhoneNumber,
                ProfileImage = staffdto.ProfileImageName,
                //designationId = staffdto.StaffDesignationId,
                Resume = staffdto.ResumeFileName,
                Designation = DesignationDto,
                HighestQualification = staffdto.HighestQualification,
                MaritalStatus = staffdto.MaritalStatus
            };

        }
        public static Staff ToCreateStaff(this CreateStaffDTO createstaffdto)
        {
            return new Staff
            {
                SchoolId = createstaffdto.SchoolId,
                FirstName = createstaffdto.FirstName,
                MiddleName = createstaffdto.MiddleName,
                LastName = createstaffdto.LastName,
                JobType = createstaffdto.JobType,
                DOB = createstaffdto.DOB,
                Email = createstaffdto.Email,
                Address = createstaffdto.Address,
                City = createstaffdto.City,
                State = createstaffdto.State,
                ZipCode = createstaffdto.Zipcode,
                PhoneNumber = createstaffdto.Mobile,
                AlternatePhoneNumber = createstaffdto.AlternateMobile,
                StaffDesignationId = createstaffdto.designationId,
                Gender = createstaffdto.Gender,
                MaritalStatus = createstaffdto.MaritalStatus,
                HighestQualification = createstaffdto.HighestQualification,
                DateOfJoin = createstaffdto.DateOfJoin,
            };
        }
public static Staffworkhistory Tocreatework(this staffworkhistorydto dto)
        {
            return new Staffworkhistory
            {
                staffId = dto.staffId,
                Assigneddate = dto.Assigneddate,
                AssignedTime = dto.AssignedTime,
                Workdetails = dto.workdetails,
                SchoolId=dto.schoolId




            };
        }
        public static Staff ToUpdateStaff(this UpdateStaffDTO updatestaffdto)
        {
            return new Staff
            {
                SchoolId = updatestaffdto.SchoolId,
                FirstName = updatestaffdto.FirstName,
                MiddleName = updatestaffdto.MiddleName,
                LastName = updatestaffdto.LastName,
                JobType = updatestaffdto.JobType,
                DOB = updatestaffdto.DOB,
                Email = updatestaffdto.Email,
                Address = updatestaffdto.Address,
                City = updatestaffdto.City,
                State = updatestaffdto.State,
                ZipCode = updatestaffdto.Zipcode,
                PhoneNumber = updatestaffdto.Mobile,
                AlternatePhoneNumber = updatestaffdto.AlternateMobile,
                StaffDesignationId = updatestaffdto.designationId,
                Gender = updatestaffdto.Gender,
                MaritalStatus = updatestaffdto.MaritalStatus,
                HighestQualification = updatestaffdto.HighestQualification,
                DateOfJoin = updatestaffdto.DateOfJoin
            };
        }
    }
}

