using SMSystem.Entity.ModelDTO.AcademicYearDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.ModelDTO.StudentDTO;

namespace SMSystem.Services.Mappers
{
    public static class AcademicYearMapper
    {
        public static GetAcademicYearDTO ToGetAcademicYearDTO(this AcademicYear AcademicYearDTO)
        {

            return new GetAcademicYearDTO
            {
                AcademicYearId = AcademicYearDTO.AcademicYearId,
                SchoolId = AcademicYearDTO.SchoolId,
                StartDate = AcademicYearDTO.StartDate,
                EndDate = AcademicYearDTO.EndDate,
                NumberofTerms = AcademicYearDTO.NumberofTerms,
                IsActive = AcademicYearDTO.IsActive,
                IsCurrentlyActive = AcademicYearDTO.IsCurrentlyActive,
                Description = AcademicYearDTO.Description,
                
            };
        }
        public static AcademicYear ToCreateAcademicYearDTO(this CreateAcademicYearDTO AcademicYearDTO)
        {

            return new AcademicYear
            {
                SchoolId = AcademicYearDTO.SchoolId,
                StartDate = AcademicYearDTO.StartDate,
                EndDate = AcademicYearDTO.EndDate,
                NumberofTerms = AcademicYearDTO.NumberofTerms,
                Description = AcademicYearDTO.Description,
                IsActive = AcademicYearDTO.IsActive,
                IsCurrentlyActive = AcademicYearDTO.SetAsCurrent,

            };
        }
        public static AcademicYear ToUpdateAcademicYearDTO(this UpdateAcademicYearDTO AcademicYearDTO)
        {

            return new AcademicYear
            {
                SchoolId = AcademicYearDTO.SchoolId,
                StartDate = AcademicYearDTO.StartDate,
                EndDate = AcademicYearDTO.EndDate,
                NumberofTerms = AcademicYearDTO.NumberofTerms,
                Description = AcademicYearDTO.Description,
                IsActive = AcademicYearDTO.IsActive,
                IsCurrentlyActive = AcademicYearDTO.SetAsCurrent,

            };
        }
        public static StudentDetailsDTO ToStudentDetailsDTO(Student student)
        {
            return new StudentDetailsDTO
            {
                FullName = $"{student.FirstName} {student.MiddelName ?? ""} {student.LastName}".Trim(),
                AdmissionPrefix = student.AdmissionPrefix,
                Admissionnumber = student.AdmissionNumber,
                ClassName = student.Class?.Name,
                DivisionName = student.Division?.Name,
                Gender = student.Gender,
                DateOfBirth = student.dob,
                Address = student.Address,
                //city = student.City,
                //state = student.State,
                pincode = student.PinCode,
                Mobile = student.Mobile,
                Email = student.Email
            };
        }
    }
}
