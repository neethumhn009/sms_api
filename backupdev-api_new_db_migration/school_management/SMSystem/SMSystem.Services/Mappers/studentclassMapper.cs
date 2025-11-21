using SMSystem.Entity.ModelDTO.AchievementDTO;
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
    public static class studentclassMapper
    {
        public static StudentDTO ToStudentDTO(this Student student, List<GetachievementDTOs> achievements )
        {
            return new StudentDTO
            {
                StudentId = student.StudentId,
                StudentName = $"{student.FirstName} {student.LastName}",
                RollNo = student.RollNo,
                Achievements = achievements ?? new List<GetachievementDTOs> () // Include achievements if available
            };
        }

        public static ClasswithstudentsDTO ToClassWithStudentsDTO(this Class classEntity, List<StudentDTO> studentDTOs, int divisionId, string divisionName)
        {
            return new ClasswithstudentsDTO
            {
                ClassId = classEntity.ClassId,
                ClassName = classEntity.Name,
                DivisionId = divisionId, // Include DivisionId
                DivisionName = divisionName, // Include DivisionName
                Students = studentDTOs
            };
        }
        public static GetachievementDTOs ToGetachievementDTOs(this StudentAchievement studDTO)
        {
            return new GetachievementDTOs
            {
                achievement_Id = studDTO.achievement_Id,
                achievementName = studDTO.achievementName,
                achievementdetails = studDTO.achievementdetails,
                achievementdate = studDTO.achievementdate
            };
        }
        public static GetStudentlistDTO ToGetStudentlist(this Student student)
        {

            // Class data handling
            var classInfo = student.Class != null ? new Class
            {
                ClassId = student.Class.ClassId,
                Name = student.Class.Name
            } : new Class { ClassId = 0, Name = "No Class Assigned" };

            // Division data handling
            var divisionInfo = student.Division != null ? new Division
            {
                DivisionId = student.Division.DivisionId,
                Name = student.Division.Name
            } : new Division { DivisionId = 0, Name = "No Division Assigned" };

            //    var medicalStatus = (student.medications != null && student.medications.Any())
            //? " Medication"
            //: "Healthy";
            //    var parents = student.ParentStudents?.Select(p => new GetStudentParentDto
            //    {
            //        Id = p.ParentId,
            //        FirstName = p.Parent.FirstName,
            //        LastName = p.Parent.LastName,
            //        Email = p.Parent.Email,
            //        PhoneNumber = p.Parent.PhoneNumber,
            //        Qualification = p.Parent.Qualification,
            //        Profession = p.Parent.Profession,
            //        RelationShip = p.Parent.Relationship,
            //        isParentLoginRequired = p.Parent.isParentLoginRequired
            //    }).ToList() ?? new List<GetStudentParentDto>();

            return new GetStudentlistDTO
            {
                StudentId = student.StudentId,
                StudentCodePrefix = student.StudentCodePrefix,
                StudentCodeNumber = student.StudentCodeNumber,
                AdmissionPrefix = student.AdmissionPrefix,
                AdmissionNumber = student.AdmissionNumber,

                RollNo = student.RollNo,
                FirstName = student.FirstName,
                MiddleName = student.MiddelName,
                LastName = student.LastName,
                Email = student.Email,
                Mobile = student.Mobile,
                Gender = student.Gender,
                AdmissionDate = student.AdmissionDate,

                //City = student.City,
                //State = student.State,



                //Religion = student.Religion,
                Class = classInfo.ToGetClassesDTO(),
                Division = divisionInfo.ToGetDivision(),

            };

        }
    }
}
