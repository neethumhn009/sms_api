using SMSystem.Entity.ModelDTO.ParentDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class ParentMapper
    {

        public static GetParentDTO ToGetParentDTO(this Parent ParentDTO)
        {
            return new GetParentDTO
            {
                Id = ParentDTO.Id,
                FirstName = ParentDTO.FirstName!,
                MiddleName = ParentDTO.MiddleName,
                LastName = ParentDTO.LastName!,
                Email = ParentDTO.Email,
                PhoneNumber = ParentDTO.PhoneNumber,
                AlternatePhoneNumber = ParentDTO.AlternatePhoneNumber,
                Relationship = ParentDTO.Relationship,
                DOB = ParentDTO.DOB,
                //Occupation = ParentDTO.,
                Qualification = ParentDTO.Qualification,
                Profession = ParentDTO.Profession,
                Address = ParentDTO.Address,
                City = ParentDTO.City,
                State = ParentDTO.State,
                PinCode = ParentDTO.PinCode,
                ProfileImageName = ParentDTO.ProfileImageName,
                isParentLoginRequired = ParentDTO.isParentLoginRequired,
                Children = ParentDTO.ParentStudents.Select(ps => new GetStudentWithClass(
                    StudentId: ps.Student.StudentId,
                    Name: $"{ps.Student?.FirstName} " +
                $"{(string.IsNullOrEmpty(ps.Student?.MiddelName) ? "" : ps.Student.MiddelName + " ")}" +
                $"{ps.Student?.LastName}".Trim(),
                    Class: ps.Student.Class?.Name ?? "Didn't Enrolled yet",
                    Division: ps.Student.Division?.Name ?? "Didn't Enrolled yet"
                )
                    ).ToList(),

                //CreatedDate = ParentDTO.CreatedDate,

            };
        }
        public static GetParentloginDto ToGetParentLoginDto(this Parent parentDto)
        {
            return new GetParentloginDto
            {
                Id = parentDto.Id,
                FirstName = parentDto.FirstName,
                LastName = parentDto.LastName,
                Email = parentDto.Email,
                PhoneNumber = parentDto.PhoneNumber,
                Relationship = parentDto.Relationship,
                ProfileImageName = parentDto.ProfileImageName
            };
        }
        public static Parent ToCreateParentDTO(this CreateParentDTO parentDTO)
        {
            return new Parent
            {
                FirstName = parentDTO.FirstName,
                LastName = parentDTO.LastName,
                Email = parentDTO.Email,
                PhoneNumber = parentDTO.PhoneNumber,
                Relationship = parentDTO.Relationship
            };
        }

        public static Parent ToUpdateParent(this UpdateParentDTO parentDTO)
        {
            return new Parent
            {
                FirstName = parentDTO.FirstName,
                MiddleName = parentDTO.MiddleName,
                LastName = parentDTO.LastName,
                PhoneNumber = parentDTO.PhoneNumber,
                Email = parentDTO.Email,
                Relationship = parentDTO.Relationship,
                DOB = parentDTO.DOB,
                Address = parentDTO.Address,
                AlternatePhoneNumber = parentDTO.AlternatePhoneNumber,
                State = parentDTO.State,
                City = parentDTO.City,
                PinCode = parentDTO.PinCode,
                isParentLoginRequired = parentDTO.isParentLoginRequired

            };
        }
    }
}
