using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.Models;
using SMSystem.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class BirthdayMapper
    {
        public static GetStudentBirthdayDTO ToGetBirthdayDto(this Student student)
        {
            var ClassData = student.Class != null ? new Class
            {
                ClassId = student.Class.ClassId,
                Name = student.Class.Name
            } : new Class { ClassId = 0, Name = "no Class assigned" };


            var DivisionData = student.Division is not null ? new Division
            {
                DivisionId = student.Division.DivisionId,
                Name = student.Division.Name
            } : new Division { DivisionId = 0, Name = "no Division assigned" };

            return new GetStudentBirthdayDTO
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                ProfileImageName = student.ProfileImageName,
                Class = ClassData.ToGetClassesDTO(),
                Division = DivisionData.ToGetDivision(),
                dob = student.dob
            };
        }
        public static GetBirthdayMessageDTO ToBirthdayMessageDto(this Student student)
        {
            return new GetBirthdayMessageDTO
            {
                StudentName = $"{student.FirstName} {student.LastName}",
                ClassName = student.Class?.Name ?? "No Class Assigned",
                DivisionName = student.Division?.Name ?? "No Division Assigned",
                Message = $"Happy Birthday, {student.FirstName}!"
            };
        }

    }
}
