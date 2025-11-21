using SMSystem.Entity.ModelDTO.ParentDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ParentstudentdetailMapper
    {
        // Map a single Student to DTO
        public static ParentstudentdetailDTO ToParentStudentDetailDTO(Student student, string parentId)
        {
            var assignedTeacher = student.Class?.Assignteachers
                .FirstOrDefault(at => at.div_id == student.Division?.DivisionId && at.class_id == student.ClassId);

            var teacher = assignedTeacher?.teacher;
            //var fullName = teacher == null
            //    ? "No Teacher Assigned"
            //    : $"{teacher.FirstName} {teacher.MiddleName} {teacher.LastName}".Trim();
            var teacherNameParts = new[] { teacher?.FirstName, teacher?.MiddleName, teacher?.LastName }
            .Where(n => !string.IsNullOrWhiteSpace(n));

            var fullName = teacher == null
                ? "No Teacher Assigned"
                : string.Join(" ", teacherNameParts);

            // Get parent with login required
            var parentWithLogin = student.ParentStudents?
                .FirstOrDefault(ps => ps.ParentId == parentId && ps.Parent.isParentLoginRequired == true)?.Parent;

            // Use parent's email if login is required
            var studentEmail = parentWithLogin?.Email ?? student.Email;
            var isParentLoginRequired = parentWithLogin?.isParentLoginRequired ?? false;

            // Get school info
            var school = student.AcademicYear?.School;

            //var studentFullName = $"{student.FirstName ?? ""} {student.MiddelName ?? ""} {student.LastName ?? ""}".Trim();
            var studentNameParts = new[] { student.FirstName, student.MiddelName, student.LastName }
            .Where(n => !string.IsNullOrWhiteSpace(n));

            var studentFullName = string.Join(" ", studentNameParts);
            var studentGender = student.Gender;
            var parentEntry = student.ParentStudents?
            .Select(ps => ps.Parent)
            .FirstOrDefault(p => p.Id == parentId);

            var parentPhoneNumber = parentEntry?.PhoneNumber;

            return new ParentstudentdetailDTO
            {
                StudentId = student.StudentId,
                studentname = studentFullName,
                StudentEmail = studentEmail,
                StudentGender = studentGender.ToString(),
                ParentId = parentId, // <-- Always use the passed-in parentId
                TeacherId = assignedTeacher?.teacher_id,
                RollNo = student.RollNo,
                ProfileImageName = student.ProfileImageName,
                SchoolId = student.SchoolId,
                SchoolName = school?.SchoolName,
                SchoolAddress = school?.Address,
                SchoolPhoneNumber = school?.MobileNumber,
                AcademicYearId = student.AcademicYear.AcademicYearId,
                AcademicYearStartDate = student.AcademicYear.StartDate,
                AcademicYearEndDate = student.AcademicYear.EndDate,
                AdmissionNumber = $"{student.AdmissionPrefix ?? ""}{student.AdmissionNumber}",
                DateOfBirth = student.dob,
                ClassName = student?.Class?.Name,
                ClassId = student?.ClassId,
                DivisionName = student?.Division?.Name,
                DivisionId = student?.DivisionId,
                ClassTeacherName = string.IsNullOrWhiteSpace(fullName) ? "No Teacher Assigned" : fullName,
                SchoolLogo = school?.Logo,
                ParentPhoneNumber = parentPhoneNumber
            };
        }

        // Map list of students to DTOs
        public static List<ParentstudentdetailDTO> ToParentStudentDetailDTO(List<Student> students, string parentId)
        {
            if (students == null || !students.Any())
            {
                return new List<ParentstudentdetailDTO>();
            }

            return students.Select(student => ToParentStudentDetailDTO(student, parentId)).ToList();
        }
    }
}
