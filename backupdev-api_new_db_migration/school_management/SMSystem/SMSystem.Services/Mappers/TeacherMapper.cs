using NuGet.DependencyResolver;
//using SMSystem.Entity.Migrations;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;

namespace SMSystem.Services.Mappers
{
    public static class TeacherMapper
    {
        public static GetTeacherDTO ToGetTeacher(this Applicationuser teacher)
        {

            return new GetTeacherDTO
            {
                Id = teacher.Id,
                //TeacherCodePrefix = teacher.TeacherCodePrefix,
                //TeacherCodeNumber = teacher.TeacherCodeNumber,
                FirstName = teacher.FirstName,
                MiddleName = teacher.MiddleName,
                LastName = teacher.LastName,
                EmployeeId = teacher.StaffId,
                Email = teacher.Email,
                dob = teacher.DOB,
                Gender = teacher.Gender,
                JobType = teacher.JobType,
                DateofJoin = teacher.DateOfJoin,
                Position = teacher.JobTitle ?? string.Empty,
                WorkExperience = teacher.Workexperience.ToString(),
                //HighestQualification = teacher.HighestQualification,
                MaritalStatus = teacher.MaritalStatus,
                Address = teacher.Address ?? string.Empty,
                State = teacher.State ?? string.Empty,
                City = teacher.City ?? string.Empty,
                PinCode = teacher.PinCode,
                PhoneNumber = teacher.PhoneNumber,
                AlternateMobile = teacher.AlternatePhoneNumber,
                ProfileImage = $"/Uploads/profile/{teacher.ProfileImageName}",
                Resume = teacher.ResumeFileName,
                //QualificationCertificates = teacher.QualificationCertificates
            };
        }

        // Conveting the CreateStudentDTO data into Student to insert into database 
        // DTO came from the request body
        // controling Client to overposting the student data, like Student Id , adminssionNumber is autogentrating so there is no need to create by the client
        public static Teacher ToCreateTeacher(this CreateTeacherDTO teacherDto)
        {
            return new Teacher
            {
                SchoolId = teacherDto.School_id,
                FirstName = teacherDto.FirstName,
                MiddleName = teacherDto.MiddleName,
                LastName = teacherDto.LastName,
                Email = teacherDto.Email,
                DOB = teacherDto.dob,
                Gender = teacherDto.Gender,
                JobType = teacherDto.JobType,
                Position = teacherDto.Position,
                Address = teacherDto.Address,
                State = teacherDto.State,
                City = teacherDto.City,
                PinCode = teacherDto.PinCode,
                PhoneNumber = teacherDto.PhoneNumber,
                AlternatePhoneNumber = teacherDto.AlternativeMobile,
                DateOfJoin = teacherDto.DateofJoin,
                //WorkExperience = teacherDto.WorkExperience,
                HighestQualification =  teacherDto.HighestQualification,
                MaritalStatus = teacherDto.MaritalStatus,
                TeacherSkills = teacherDto.Skills.Select(skill => new TeacherSkills { Title = skill }).ToList(),
                TeacherSubject = teacherDto.SubjectId.Select(subjectId => new TeacherSubject { subjectId = subjectId }).ToList(),
                
                TeacherIntrests = teacherDto.Interests.Select(intrest => new TeacherIntrest { Name = intrest }).ToList(),
            };
         
       
            }

        
        }


    }
    
