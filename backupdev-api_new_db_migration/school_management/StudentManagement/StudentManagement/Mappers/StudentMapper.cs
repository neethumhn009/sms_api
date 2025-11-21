using StudentManagement.Models;
using StudentManagement.ModelsDTO;

namespace StudentManagement.Mappers
{
    public static class StudentMapper
    {
        public static GetStudentDTO ToStudentDTO(this Student studentDto)
        {

            return new GetStudentDTO
            {
                Id = studentDto.Id,
                AdmissionNumber = studentDto.AdmissionNumber,
                AdminssionDate = studentDto.AdminssionDate,
                RollNumber = studentDto.RollNumber,
                FirstName = studentDto.FirstName,
                MiddelName = studentDto.MiddelName,
                LastName = studentDto.LastName,
                DateOfBirth = studentDto.DateOfBirth,
                Gender = studentDto.Gender,
                Address = studentDto.Address,
                City = studentDto.City,
                State = studentDto.State,
                ZipCode = studentDto.ZipCode,
                MobileNumber = studentDto.MobileNumber,
                AlternativeMobileNumber = studentDto.AlternativeMobileNumber,
                PreviousSchool = studentDto.PreviousSchool,
            };
        }
        public static Student ToCreateStudentDTO(this CreateStudentDTO studentDto)
        {

            return new Student
            {
                AdmissionNumber = studentDto.AdmissionNumber,
                AdminssionDate = studentDto.AdminssionDate,
                FirstName = studentDto.FirstName,
                MiddelName = studentDto.MiddelName,
                LastName = studentDto.LastName,
                DateOfBirth = studentDto.DateOfBirth,
                Gender = studentDto.Gender,
                Address = studentDto.Address,
                MobileNumber = studentDto.MobileNumber,
                PreviousSchool = studentDto.PreviousSchool,
            };
        }
        public static Student ToUpdateStudentDTO(this UpdateStudentDTO studentDto)
        {

            return new Student
            {
                AdmissionNumber = studentDto.AdmissionNumber,
                AdminssionDate = studentDto.AdminssionDate,
                RollNumber = studentDto.RollNumber,
                FirstName = studentDto.FirstName,
                MiddelName = studentDto.MiddelName,
                LastName = studentDto.LastName,
                DateOfBirth = studentDto.DateOfBirth,
                Gender = studentDto.Gender,
                Address = studentDto.Address,
                City = studentDto.City,
                State = studentDto.State, 
                ZipCode = studentDto.ZipCode,
                MobileNumber = studentDto.MobileNumber,
                AlternativeMobileNumber = studentDto.AlternativeMobileNumber,
                PreviousSchool = studentDto.PreviousSchool,
            };
        }
    }
}
